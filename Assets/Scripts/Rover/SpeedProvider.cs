using UnityEngine;

namespace Vehicle.Rover
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SpeedProvider : MonoBehaviour
    {
        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        public float KilometersPerHour
            => body == null ? 0f : body.velocity.magnitude * 3.6f;
    }
}
