using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class WeaponSystem : SystemMainThreadFilter<WeaponSystem.Filter>
    {
        public struct Filter
        {
            public EntityRef Entity;
            public PlayerWeapon* Weapon;
            public PlayerAim* Aim;
            public Transform2D* Transform;
            public PlayerLink* PlayerLink;
        }

        public override void Update(Frame f, ref Filter filter)
        {
            if (f.Has<Dead>(filter.Entity))
            {
                return;
            }

            if (filter.Weapon->Cooldown > 0)
            {
                filter.Weapon->Cooldown -= f.DeltaTime;
                return;
            }

            var input = f.GetPlayerInput(filter.PlayerLink->PlayerRef);
            if (!input->Fire)
            {
                return;
            }

            filter.Weapon->Cooldown = filter.Weapon->FireRate;

            var dir = filter.Aim->Direction;
            if (dir.SqrMagnitude < FP.Epsilon)
            {
                return;
            }

            dir = dir.Normalized;

            var origin = filter.Transform->Position + dir * filter.Weapon->RaycastOffset;
            var hit = f.Physics2D.Raycast(origin, dir, filter.Weapon->Range);

            f.Events.Shoot(filter.Entity, origin, dir, filter.Weapon->Range);

            if (!hit.HasValue)
            {
                return;
            }

            var hitEntity = hit.Value.Entity;

            if (f.Has<Dead>(hitEntity))
            {
                return;
            }

            if (f.Unsafe.TryGetPointer<Health>(hitEntity, out var health))
            {
                health->Current -= filter.Weapon->Damage;

                if (health->Current <= 0)
                {
                    f.Add<Dead>(hitEntity);
                    var respawn = new RespawnTimer
                    {
                        TimeRemaining = FP.FromFloat_UNSAFE(3f),
                    };

                    f.Set(hitEntity, respawn);

                    f.Events.PlayerKilled(filter.Entity, hitEntity);
                }
            }
        }
    }
}