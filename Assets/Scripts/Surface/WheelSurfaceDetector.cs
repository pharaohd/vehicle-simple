using UnityEngine;

namespace Vehicle.Surface
{

    [RequireComponent(typeof(WheelCollider))]
    public sealed class WheelSurfaceDetector : MonoBehaviour
    {
        [SerializeField] private WheelCollider wheelCollider;
        [SerializeField] private float defaultForwardStiffness = 1.5f;
        [SerializeField] private float defaultSidewaysStiffness = 1.5f;

        private SurfaceTag lastTag;

        private void Reset() => wheelCollider = GetComponent<WheelCollider>();

        private void Awake()
        {
            if (wheelCollider == null) wheelCollider = GetComponent<WheelCollider>();
        }

        public void SetDefault(float forwardStiffness, float sidewaysStiffness)
        {
            defaultForwardStiffness = forwardStiffness;
            defaultSidewaysStiffness = sidewaysStiffness;
            ApplyStiffness(defaultForwardStiffness, defaultSidewaysStiffness);
            lastTag = null;
        }

        private void FixedUpdate()
        {
            if (wheelCollider == null) return;

            if (!wheelCollider.GetGroundHit(out WheelHit hit))
                return;

            var tag = hit.collider != null
                ? hit.collider.GetComponentInParent<SurfaceTag>()
                : null;

            if (tag == lastTag) return;
            lastTag = tag;

            if (tag != null)
                ApplyStiffness(tag.ForwardStiffness, tag.SidewaysStiffness);
            else
                ApplyStiffness(defaultForwardStiffness, defaultSidewaysStiffness);
        }

        private void ApplyStiffness(float forward, float sideways)
        {
            var fwd = wheelCollider.forwardFriction;
            fwd.stiffness = forward;
            wheelCollider.forwardFriction = fwd;

            var side = wheelCollider.sidewaysFriction;
            side.stiffness = sideways;
            wheelCollider.sidewaysFriction = side;
        }
    }
}
