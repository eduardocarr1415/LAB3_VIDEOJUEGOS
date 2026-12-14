using UnityEngine;
using UnityEngine.InputSystem;

namespace CrystalForest
{
    // Replace this input source with owner-authorized input when adding Netcode.
    public sealed class LocalPlayerInput : MonoBehaviour
    {
        public bool AcceptInput { get; set; }
        public Vector2 Direction { get; private set; }
        void Update()
        {
            var k = Keyboard.current;
            Direction = !AcceptInput || k == null ? Vector2.zero : Vector2.ClampMagnitude(new Vector2(
                (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0),
                (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0)), 1);
        }
    }
}
