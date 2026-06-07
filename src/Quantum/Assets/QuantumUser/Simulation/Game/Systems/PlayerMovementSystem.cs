using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class PlayerMovementSystem : SystemMainThreadFilter<PlayerMovementSystem.Filter>
    {
        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PlayerController* Controller;
        }

        public override void Update(Frame f, ref Filter filter)
        {
            if (f.Has<Dead>(filter.Entity))
            {
                return;
            }

            Input* input = default;
            if (f.Unsafe.TryGetPointer(filter.Entity, out PlayerLink* playerLink))
            {
                input = f.GetPlayerInput(playerLink->PlayerRef);
            }

            var moveInput = input->Move;
            if (moveInput.SqrMagnitude > FP._1)
            {
                moveInput = moveInput.Normalized;
            }

            filter.Transform->Position += moveInput * filter.Controller->Speed * f.DeltaTime;
        }
    }
}