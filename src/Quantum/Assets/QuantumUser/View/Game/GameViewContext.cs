using Quantum;
using UnityEngine;

namespace QuantumUser.View.Game
{
    public class GameViewContext : QuantumMonoBehaviour, IQuantumViewContext
    {
        public Camera Camera;
        public Transform LocalPlayerTransform;
    }
}