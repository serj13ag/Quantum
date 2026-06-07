namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class CommandRunSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<PlayerLink>();

            for (var player = 0; player < f.MaxPlayerCount; player++)
            {
                var command = f.GetPlayerCommand(player) as ShootAllCommand;

                if (command == null)
                {
                    continue;
                }

                while (filter.NextUnsafe(out var entity, out var link))
                {
                    if (link->PlayerRef == player)
                    {
                        command.Execute(f, entity);
                        break;
                    }
                }
            }
        }
    }
}