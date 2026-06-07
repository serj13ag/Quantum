using TMPro;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class KillFeedItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _lifetime = 3f;

        public void Initialize(string killer, string victim)
        {
            _text.text = $"{killer} killed {victim}";

            Destroy(gameObject, _lifetime);
        }
    }
}