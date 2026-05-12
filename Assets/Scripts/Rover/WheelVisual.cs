using UnityEngine;

namespace Vehicle.Rover
{
    [RequireComponent(typeof(WheelCollider))]
    public sealed class WheelVisual : MonoBehaviour
    {
        private static readonly Quaternion CylinderAxisToWheelAxis = Quaternion.Euler(0f, 0f, 90f);

        [SerializeField] private WheelCollider wheelCollider;
        [SerializeField] private Transform visual;

        private void Reset() => wheelCollider = GetComponent<WheelCollider>();

        public void Bind(WheelCollider collider, Transform visualTransform)
        {
            wheelCollider = collider;
            visual = visualTransform;
        }

        private void LateUpdate()
        {
            if (wheelCollider == null || visual == null) return;
            wheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            visual.SetPositionAndRotation(pos, rot * CylinderAxisToWheelAxis);
        }
    }
}
