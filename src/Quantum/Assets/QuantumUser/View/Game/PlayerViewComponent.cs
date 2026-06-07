using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class PlayerViewComponent : QuantumEntityViewComponent<GameViewContext>
    {
        [SerializeField] private Transform _gunModel;
        [SerializeField] private SpriteRenderer _modelSprite;
        [SerializeField] private SpriteRenderer _gunSprite;

        public override void OnActivate(Frame frame)
        {
            base.OnActivate(frame);

            var playerLink = frame.Get<PlayerLink>(EntityRef);
            if (Game.PlayerIsLocal(playerLink.PlayerRef))
            {
                ViewContext.LocalPlayerTransform = transform;
            }

            var playerData = frame.GetPlayerData(playerLink.PlayerRef);
            ViewContext.Nicknames.Add(playerLink.PlayerRef, playerData.PlayerNickname);

            SetColors(playerLink.PlayerRef);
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

        private void SetColors(PlayerRef playerRef)
        {
            var color = Helpers.ColorHelper.GetColorForPlayer(playerRef._index);
            _modelSprite.color = color;
            _gunSprite.color = color;
        }
    }
}