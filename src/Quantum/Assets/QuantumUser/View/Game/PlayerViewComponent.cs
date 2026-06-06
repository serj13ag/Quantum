using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class PlayerViewComponent : QuantumEntityViewComponent<GameViewContext>
    {
        [SerializeField] private Transform _gunModel;

        public override void OnActivate(Frame frame)
        {
            base.OnActivate(frame);

            var playerLink = frame.Get<PlayerLink>(EntityRef);
            if (Game.PlayerIsLocal(playerLink.PlayerRef))
            {
                ViewContext.LocalPlayerTransform = transform;
            }
        }

        public override void OnUpdateView()
        {
            base.OnUpdateView();

            UpdateGunRotation();
        }

        private void UpdateGunRotation()
        {
            var facing = PredictedFrame.Get<PlayerAim>(EntityRef);
            var dir = facing.Direction.ToUnityVector2();

            if (dir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            _gunModel.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
}