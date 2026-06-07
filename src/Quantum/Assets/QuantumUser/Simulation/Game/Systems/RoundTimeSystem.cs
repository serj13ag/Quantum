using Photon.Deterministic;

namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public class RoundTimeSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var round = f.GetSingleton<Round>();

            if (!round.IsActive)
            {
                return;
            }

            round.TimeRemaining -= f.DeltaTime;

            if (round.TimeRemaining > FP._0)
            {
                f.SetSingleton(round);
                return;
            }

            round.IsActive = false;
            f.SetSingleton(round);

            f.Signals.OnRoundEnded();
        }
    }
}