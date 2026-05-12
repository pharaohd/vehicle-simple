using UnityEngine;
using Vehicle.Config;

namespace Vehicle.Rover
{
    /// <summary>
    /// Builds a rover instance at the given pose. Abstracted so different rover
    /// variants (e.g. 4-wheel vs 6-wheel, tracked, articulated) can be swapped
    /// via DI without touching the flow controller.
    /// </summary>
    public interface IRoverFactory
    {
        Rover Create(RoverConfig config, Vector3 position, Quaternion rotation);
    }
}
