using Quantum;
using TMPro;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class RoundTimeSceneViewComponent : QuantumSceneViewComponent
    {
        [SerializeField] private TMP_Text _roundTimeText;

        private void Update()
        {
            if (PredictedFrame == null)
            {
                return;
            }

            if (!PredictedFrame.TryGetSingleton<Round>(out var round))
            {
                return;
            }

            if (!round.IsActive)
            {
                _roundTimeText.text = "ROUND END";
                return;
            }

            _roundTimeText.text = FormatTime(round.TimeRemaining.AsFloat);
        }

        private string FormatTime(float time)
        {
            var minutes = Mathf.FloorToInt(time / 60f);
            var secs = Mathf.FloorToInt(time % 60f);

            return $"{minutes:00}:{secs:00}";
        }
    }
}