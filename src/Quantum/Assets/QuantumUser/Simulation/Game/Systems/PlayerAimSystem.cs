namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class PlayerAimSystem : SystemMainThreadFilter<PlayerAimSystem.Filter>
    {
        public struct Filter
        {
            public EntityRef Entity;
            public PlayerAim* Aim;
        }

        public override void Update(Frame f, ref Filter filter)
        {
            Input* input = default;
            if (f.Unsafe.TryGetPointer(filter.Entity, out PlayerLink* playerLink))
            {
                input = f.GetPlayerInput(playerLink->PlayerRef);
            }

            filter.Aim->Direction = input->Aim;
        }
    }
}