using Photon.Deterministic;
using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class GameInput : MonoBehaviour
    {
        private void OnEnable()
        {
            QuantumCallback.Subscribe(this, (CallbackPollInput callback) => PollInput(callback));
        }

        public void PollInput(CallbackPollInput callback)
        {
            Quantum.Input input = new Quantum.Input();

            var move = new Vector2();
            move.x = UnityEngine.Input.GetAxisRaw("Horizontal");
            move.y = UnityEngine.Input.GetAxisRaw("Vertical");

            input.Move = move.ToFPVector2();

            callback.SetInput(input, DeterministicInputFlags.Repeatable);
        }
    }
}