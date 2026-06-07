namespace Quantum.QuantumUser.Simulation.Game.Systems
{
    public class RoundInitSystem : SystemMainThread
    {
        public override void OnInit(Frame f)
        {
            base.OnInit(f);

            if (f.TryGetSingleton(out Round _))
            {
                return;
            }

            var entity = f.Create();
            f.Add(entity, new Round
            {
                TimeRemaining = f.RuntimeConfig.RoundTime,
                IsActive = true,
            });
        }

        public override void Update(Frame f)
        {
        }
    }
}