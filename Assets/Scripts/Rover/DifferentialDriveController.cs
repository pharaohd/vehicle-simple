using UnityEngine;
using Vehicle.Input;

namespace Vehicle.Rover
{
    public sealed class DifferentialDriveController : MonoBehaviour
    {
        [SerializeField] private WheelMotor[] leftWheels;
        [SerializeField] private WheelMotor[] rightWheels;
        [SerializeField] private Rigidbody body;
        
        [SerializeField] private float yawAssistAccel = 6f;

        private IRoverInput input;

        public void Bind(IRoverInput input, WheelMotor[] left, WheelMotor[] right)
        {
            this.input = input;
            this.leftWheels = left;
            this.rightWheels = right;
            if (body == null) body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (input == null) return;

            var sample = input.Read();

            float left = Mathf.Clamp(sample.Forward + sample.Turn, -1f, 1f);
            float right = Mathf.Clamp(sample.Forward - sample.Turn, -1f, 1f);

            ApplyThrottle(leftWheels, left);
            ApplyThrottle(rightWheels, right);

            if (body != null && Mathf.Abs(sample.Turn) > 0.001f)
            {
                float assistFactor = 1f - Mathf.Abs(sample.Forward);
                float accel = sample.Turn * assistFactor * yawAssistAccel;
                body.AddTorque(0f, accel, 0f, ForceMode.Acceleration);
            }
        }

        private static void ApplyThrottle(WheelMotor[] wheels, float throttle)
        {
            if (wheels == null) return;
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] != null) wheels[i].SetThrottle(throttle);
            }
        }
    }
}
