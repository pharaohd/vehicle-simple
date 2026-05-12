using UnityEngine;
using UnityEngine.InputSystem;

namespace Vehicle.Input
{
    public sealed class GamepadRoverInput : IRoverInput
    {
        private readonly float deadzone;

        public GamepadRoverInput(float deadzone = 0.15f)
        {
            this.deadzone = Mathf.Clamp01(deadzone);
        }

        public RoverInputSample Read()
        {
            var gp = Gamepad.current;
            if (gp == null) return RoverInputSample.Zero;

            Vector2 stick = gp.leftStick.ReadValue();
            if (stick.magnitude < deadzone) return RoverInputSample.Zero;

            return new RoverInputSample(stick.y, stick.x);
        }
    }
}
