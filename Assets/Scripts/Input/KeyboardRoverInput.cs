using UnityEngine.InputSystem;

namespace Vehicle.Input
{
    public sealed class KeyboardRoverInput : IRoverInput
    {
        public RoverInputSample Read()
        {
            var kb = Keyboard.current;
            if (kb == null) return RoverInputSample.Zero;

            float forward = 0f;
            if (kb.wKey.isPressed) forward += 1f;
            if (kb.sKey.isPressed) forward -= 1f;

            float turn = 0f;
            if (kb.dKey.isPressed) turn += 1f;
            if (kb.aKey.isPressed) turn -= 1f;

            return new RoverInputSample(forward, turn);
        }
    }
}
