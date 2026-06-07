using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class RespawnSystem : SystemMainThreadFilter<RespawnSystem.Filter>
    {
        public struct Filter
        {
            public EntityRef Entity;
            public RespawnTimer* Respawn;
            public Health* Health;
            public Transform2D* Transform;
        }

        public override void Update(Frame f, ref Filter filter)
        {
            filter.Respawn->TimeRemaining -= f.DeltaTime;

            if (filter.Respawn->TimeRemaining > 0)
            {
                return;
            }

            filter.Health->Current = filter.Health->Max;

            var spawnPoints = f.RuntimeConfig.SpawnPoints;
            var randomIndex = f.RNG->Next(0, spawnPoints.Length);
            var spawnPoint = spawnPoints[randomIndex];

            filter.Transform->Position = spawnPoint;

            f.Remove<Dead>(filter.Entity);
            f.Remove<RespawnTimer>(filter.Entity);
        }
    }
}