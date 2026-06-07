using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class RespawnSetupSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var deadFilter = f.Filter<Dead>();

            while (deadFilter.NextUnsafe(out var entity, out _))
            {
                if (f.Has<RespawnTimer>(entity))
                {
                    continue;
                }

                f.Add(entity, new RespawnTimer
                {
                    TimeRemaining = FP.FromFloat_UNSAFE(3),
                });
            }
        }
    }
}