using UnityEngine;

namespace Vehicle.Spawn
{
    /// <summary>
    /// Marker on a scene object whose Transform defines where the rover spawns.
    /// </summary>
    public sealed class SpawnPoint : MonoBehaviour
    {
#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.15f);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 0.3f);
        }
#endif
    }
}
