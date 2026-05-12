using UnityEngine;
using Vehicle.Config;

namespace Vehicle.Rover
{
    public static class BodyBuilder
    {
        public static GameObject Build(GameObject prefab, RoverConfig cfg)
        {
            if (prefab == null)
            {
                Debug.LogError("[BodyBuilder] Body prefab is not assigned in installer.");
                return null;
            }

            var body = Object.Instantiate(prefab);
            body.name = "Body";
            body.transform.localScale = new Vector3(
                cfg.BodyWidthMeters,
                cfg.BodyHeightMeters,
                cfg.BodyLengthMeters);
            return body;
        }
    }
}
