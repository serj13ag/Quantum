namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public unsafe class PlayerSpawnSystem : SystemSignalsOnly, ISignalOnPlayerAdded
    {
        public void OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
        {
            var data = f.GetPlayerData(player);
            var prototype = f.FindAsset(data.PlayerAvatar);

            var entity = f.Create(prototype);
            f.Add(entity, new PlayerLink
            {
                PlayerRef = player,
            });
        }
    }
}