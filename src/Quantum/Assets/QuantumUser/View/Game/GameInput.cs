using Photon.Deterministic;
using Quantum;
using Quantum.QuantumUser.Simulation.Game;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class GameInput : MonoBehaviour
    {
        [SerializeField] private GameViewContext _gameViewContext;

        private void OnEnable()
        {
            QuantumCallback.Subscribe(this, (CallbackPollInput callback) => PollInput(callback));
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1))
            {
                QuantumRunner.Default.Game.SendCommand(new ShootAllCommand()
                {
                    Damage = 50f.ToFP(),
                });
            }
        }

        private void PollInput(CallbackPollInput callback)
        {
            var input = new Quantum.Input
            {
                Move = PollMove(),
                Aim = PollAim(),
                Fire = PollFire(),
            };

            callback.SetInput(input, DeterministicInputFlags.Repeatable);
        }

        private static FPVector2 PollMove()
        {
            var inputMove = new Vector2(UnityEngine.Input.GetAxisRaw("Horizontal"), UnityEngine.Input.GetAxisRaw("Vertical"));
            return inputMove.ToFPVector2();
        }

        private FPVector2 PollAim()
        {
            var mouseScreen = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            var mouseWorld = _gameViewContext.Camera.ScreenToWorldPoint(mouseScreen);
            mouseWorld.z = 0f;

            Vector2 aimDirection = mouseWorld - _gameViewContext.LocalPlayerTransform.position;

            if (aimDirection.sqrMagnitude > 0.0001f)
            {
                aimDirection.Normalize();
            }

            return aimDirection.ToFPVector2();
        }

        private Button PollFire()
        {
            return UnityEngine.InputSystem.Mouse.current.leftButton.isPressed;
        }
    }
}