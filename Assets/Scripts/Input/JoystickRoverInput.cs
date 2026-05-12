using UnityEngine;
using UnityEngine.InputSystem;

namespace Vehicle.Input
{
    public sealed class JoystickRoverInput : IRoverInput
    {
        private readonly float deadzone;
        private readonly bool invertForward;
        private readonly bool invertTurn;

        public JoystickRoverInput(
            float deadzone = 0.08f,
            bool invertForward = false,
            bool invertTurn = false)
        {
            this.deadzone = Mathf.Clamp01(deadzone);
            this.invertForward = invertForward;
            this.invertTurn = invertTurn;
        }

        public RoverInputSample Read()
        {
            var device = Joystick.current;
            if (device == null) return RoverInputSample.Zero;

            Vector2 stick = device.stick.ReadValue();
            if (stick.magnitude < deadzone) return RoverInputSample.Zero;

            float forward = invertForward ? -stick.y : stick.y;
            float turn = invertTurn ? -stick.x : stick.x;

            return new RoverInputSample(forward, turn);
        }
    }
}
