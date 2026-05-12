using UnityEngine;
using Vehicle.UI;
using Zenject;

namespace Vehicle.CameraRig
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new Vector3(0f, 1.2f, -2.0f);
        [SerializeField, Range(0f, 1f)] private float positionSmoothing = 0.12f;
        [SerializeField, Range(0f, 1f)] private float rotationSmoothing = 0.18f;
        [SerializeField] private Vector3 lookOffset = new Vector3(0f, 0.1f, 0f);

        [Inject] private AppFlowController flow;

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (flow == null || flow.CurrentRover == null) return;

            var target = flow.CurrentRover.transform;
            Vector3 desired = target.position + target.rotation * offset;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, positionSmoothing);

            var lookTarget = target.position + target.rotation * lookOffset;
            var desiredRot = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Pow(rotationSmoothing, Time.deltaTime * 60f));
        }
    }
}
