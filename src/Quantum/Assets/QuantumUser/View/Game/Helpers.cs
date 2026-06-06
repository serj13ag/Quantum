using UnityEngine;

namespace QuantumUser.View.Game
{
    public static class Helpers
    {
        public static class ColorHelper
        {
            public static Color GetColorForPlayer(int playerIndex)
            {
                return playerIndex switch
                {
                    1 => Color.red,
                    2 => Color.yellow,
                    3 => Color.green,
                    4 => Color.blue,
                    _ => Color.white,
                };
            }
        }
    }
}