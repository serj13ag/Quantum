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

                var respawnTime = f.RuntimeConfig.RespawnTime;

                f.Add(entity, new RespawnTimer
                {
                    TimeRemaining = respawnTime,
                });
            }
        }
    }
}