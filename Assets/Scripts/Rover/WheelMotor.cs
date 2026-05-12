using UnityEngine;

namespace Vehicle.Rover
{
    [RequireComponent(typeof(WheelCollider))]
    public sealed class WheelMotor : MonoBehaviour
    {
        [SerializeField] private WheelCollider wheelCollider;
        [SerializeField] private float maxRpm = 3500f;
        [SerializeField] private float stallTorqueNm = 5f;
        [SerializeField] private float brakeTorque = 20f;

        private float currentThrottle;

        private void Reset() => wheelCollider = GetComponent<WheelCollider>();

        private void Awake()
        {
            if (wheelCollider == null) wheelCollider = GetComponent<WheelCollider>();
        }

        public WheelCollider Collider => wheelCollider;

        public void Configure(float maxRpm, float stallTorqueNm, float brakeTorque)
        {
            this.maxRpm = Mathf.Max(1f, maxRpm);
            this.stallTorqueNm = Mathf.Max(0.0001f, stallTorqueNm);
            this.brakeTorque = Mathf.Max(0f, brakeTorque);
        }

        public void SetThrottle(float throttle)
        {
            currentThrottle = Mathf.Clamp(throttle, -1f, 1f);
        }

        private void FixedUpdate()
        {
            if (wheelCollider == null) return;

            bool wantsCoast = Mathf.Abs(currentThrottle) < 0.001f;

            if (wantsCoast)
            {
                wheelCollider.motorTorque = 0f;
                wheelCollider.brakeTorque = 0f;
                return;
            }

            wheelCollider.brakeTorque = 0f;

            float currentRpm = wheelCollider.rpm;
            float omegaFraction = currentRpm / maxRpm;
            float torque = stallTorqueNm * (currentThrottle - omegaFraction);
            torque = Mathf.Clamp(torque, -stallTorqueNm, stallTorqueNm);
            wheelCollider.motorTorque = torque;
        }
    }
}
