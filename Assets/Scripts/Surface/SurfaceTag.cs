using UnityEngine;

namespace Vehicle.Surface
{
    /// <summary>
    /// Tags a GameObject (terrain, ramp, patch of dirt, etc.) with friction
    /// characteristics that wheels adopt while rolling on it.
    /// </summary>
    public sealed class SurfaceTag : MonoBehaviour
    {

        [Header("WheelFrictionCurve stiffness on this surface")]
        [Tooltip("Forward grip — resistance to slipping along the rolling direction. Low = lots of wheelspin/skidding under throttle.")]
        [Range(0.1f, 5f)] public float ForwardStiffness = 1.5f;

        [Tooltip("Sideways grip — resistance to lateral sliding. Low = drifty, slips out in turns.")]
        [Range(0.1f, 5f)] public float SidewaysStiffness = 1.5f;
    }
}
