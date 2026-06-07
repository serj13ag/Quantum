using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class ShootDamageSystem : SystemSignalsOnly, ISignalOnShoot
    {
        public void OnShoot(Frame f, EntityRef shooter, EntityRef target, FP damage)
        {
            if (f.Has<Dead>(target))
            {
                return;
            }

            if (!f.Unsafe.TryGetPointer<Health>(target, out var health))
            {
                return;
            }

            health->Current -= damage;

            if (health->Current > 0)
            {
                return;
            }

            f.Add<Dead>(target);

            f.Events.PlayerKilled(shooter, target);
        }
    }
}