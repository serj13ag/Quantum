namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class RoundRestartSystem : SystemSignalsOnly, ISignalOnRoundEnded
    {
        public void OnRoundEnded(Frame f)
        {
            ResetPlayers(f);

            f.SetSingleton(new Round()
            {
                TimeRemaining = f.RuntimeConfig.RoundTime,
                IsActive = true,
            });
        }

        private void ResetPlayers(Frame f)
        {
            var players = f.Filter<Player>();

            var i = 0;

            while (players.NextUnsafe(out var entity, out _))
            {
                f.Remove<Dead>(entity);

                if (f.Unsafe.TryGetPointer<Health>(entity, out var health))
                {
                    health->Current = health->Max;
                }

                if (f.Unsafe.TryGetPointer<Transform2D>(entity, out var t))
                {
                    var spawnPoints = f.RuntimeConfig.SpawnPoints;
                    var spawn = spawnPoints[i % spawnPoints.Length];
                    t->Position = spawn;
                }

                if (f.Unsafe.TryGetPointer<PlayerWeapon>(entity, out var weapon))
                {
                    weapon->Cooldown = 0;
                }

                i++;
            }
        }
    }
}