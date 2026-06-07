using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class CameraFollowViewComponent : QuantumEntityViewComponent<GameViewContext>
    {
        [SerializeField] private Vector3 _offset;
        [SerializeField] private float _lerpSpeed = 4;

        private bool _isLocal;

        public override void OnActivate(Frame frame)
        {
            var playerLink = frame.Get<PlayerLink>(EntityRef);
            _isLocal = Game.PlayerIsLocal(playerLink.PlayerRef);
        }

        public override void OnUpdateView()
        {
            if (!_isLocal)
            {
                return;
            }

            var currentCameraPos = ViewContext.Camera.transform.position;
            var targetPosition = transform.position + _offset;

            ViewContext.Camera.transform.position = Vector3.Lerp(currentCameraPos, targetPosition, Time.deltaTime * _lerpSpeed);
            ViewContext.Camera.transform.LookAt(transform);
        }
    }
}