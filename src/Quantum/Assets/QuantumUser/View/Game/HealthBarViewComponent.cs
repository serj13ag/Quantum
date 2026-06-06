using Quantum;
using UnityEngine;
using UnityEngine.UI;

namespace QuantumUser.View.Game
{
    public class HealthBarViewComponent : QuantumEntityViewComponent
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private Image _healthFillImage;

        private bool _showHealthBar;

        public override void OnActivate(Frame frame)
        {
            base.OnActivate(frame);

            var playerLink = frame.Get<PlayerLink>(EntityRef);
            _showHealthBar = !Game.PlayerIsLocal(playerLink.PlayerRef);

            _canvas.gameObject.SetActive(_showHealthBar);
        }

        public override void OnUpdateView()
        {
            base.OnUpdateView();

            if (!_showHealthBar)
            {
                return;
            }

            var health = PredictedFrame.Get<Health>(EntityRef);

            var percent = health.Max > 0
                ? health.Current.AsFloat / health.Max.AsFloat
                : 0f;

            _healthFillImage.fillAmount = percent;
        }
    }
}