using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class ShootLineViewComponent : QuantumEntityViewComponent
    {
        [SerializeField] private LineRenderer _line;
        [SerializeField] private float _duration = 0.05f;

        private float _timer;

        public override void OnInitialize()
        {
            base.OnInitialize();

            _line.enabled = false;

            QuantumEvent.Subscribe<EventShoot>(this, OnShoot);
        }

        public override void OnActivate(Frame frame)
        {
            base.OnActivate(frame);

            var playerLink = frame.Get<PlayerLink>(EntityRef);
            SetColors(playerLink.PlayerRef);
        }

        public override void OnUpdateView()
        {
            base.OnUpdateView();

            if (_timer <= 0)
            {
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer <= 0)
            {
                _line.enabled = false;
            }
        }

        private void OnShoot(EventShoot callback)
        {
            if (callback.Shooter != EntityRef)
            {
                return;
            }

            var origin = callback.Origin.ToUnityVector2();
            var dir = callback.Direction.ToUnityVector2();

            var start = new Vector3(origin.x, origin.y, 0);
            var end = start + new Vector3(dir.x, dir.y, 0) * callback.Range.AsFloat;

            _line.SetPosition(0, start);
            _line.SetPosition(1, end);

            _line.enabled = true;
            _timer = _duration;
        }

        private void SetColors(PlayerRef playerRef)
        {
            var color = Helpers.ColorHelper.GetColorForPlayer(playerRef._index);
            _line.startColor = color;
            _line.endColor = color;
        }
    }
}