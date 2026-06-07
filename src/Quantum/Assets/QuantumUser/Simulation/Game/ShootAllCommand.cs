using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game
{
    public unsafe class ShootAllCommand : DeterministicCommand
    {
        public FP Damage;

        public override void Serialize(BitStream stream)
        {
            stream.Serialize(ref Damage);
        }

        public void Execute(Frame f, EntityRef self)
        {
            var filter = f.Filter<Player>();

            while (filter.NextUnsafe(out var entity, out _))
            {
                if (entity == self)
                {
                    continue;
                }

                f.Signals.OnShoot(self, entity, Damage);
            }
        }
    }
}