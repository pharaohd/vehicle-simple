using UnityEngine;

namespace Vehicle.Rover
{
    /// <summary>
    /// Holds prefab references the factory uses to spawn the rover.
    /// </summary>
    public sealed class RoverPrefabs
    {
        public GameObject BodyPrefab { get; }
        public GameObject WheelPrefab { get; }

        public RoverPrefabs(GameObject bodyPrefab, GameObject wheelPrefab)
        {
            BodyPrefab = bodyPrefab;
            WheelPrefab = wheelPrefab;
        }
    }
}
