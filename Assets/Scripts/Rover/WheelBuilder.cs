using UnityEngine;
using Vehicle.Config;
using Vehicle.Surface;

namespace Vehicle.Rover
{
    public static class WheelBuilder
    {
        public static GameObject Build(string name, GameObject prefab, RoverConfig cfg)
        {
            if (prefab == null)
            {
                Debug.LogError($"[WheelBuilder] Wheel prefab is not assigned in installer (requested '{name}').");
                return null;
            }

            var wheel = Object.Instantiate(prefab);
            wheel.name = name;

            var wc = wheel.GetComponent<WheelCollider>();
            if (wc == null)
            {
                Debug.LogError("[WheelBuilder] Wheel prefab is missing WheelCollider on root.");
                return wheel;
            }
            ConfigureWheelCollider(wc, cfg);

            var motor = wheel.GetComponent<WheelMotor>();
            if (motor != null)
                motor.Configure(cfg.MaxRpm, ComputeStallTorquePerWheel(cfg), brakeTorque: 5f);
            
            var detector = wheel.GetComponent<WheelSurfaceDetector>();
            if (detector == null) detector = wheel.AddComponent<WheelSurfaceDetector>();
            detector.SetDefault(forwardStiffness: 1.5f, sidewaysStiffness: 1.5f);
            
            var visual = wheel.transform.Find("Visual");
            if (visual != null)
            {
                float wheelWidth = ComputeWheelWidth(cfg);
                const float meshNaturalHeight = 0.4f;
                visual.localScale = new Vector3(
                    cfg.WheelDiameterMeters,
                    wheelWidth / meshNaturalHeight,
                    cfg.WheelDiameterMeters);
            }

            return wheel;
        }
        
        public static float ComputeStallTorquePerWheel(RoverConfig cfg)
        {
            float omegaNoLoad = cfg.MaxRpm * Mathf.PI * 2f / 60f;
            return cfg.MotorPowerWatts / Mathf.Max(0.0001f, omegaNoLoad);
        }

        public static float ComputeWheelWidth(RoverConfig cfg)
            => Mathf.Max(0.01f, cfg.WheelDiameterMeters * 0.4f);

        private const float SuspensionDistanceFactor = 0.5f;
        private const float SuspensionTargetPosition = 0.5f;

        public static float ComputeSuspensionRestHang(RoverConfig cfg)
            => cfg.WheelRadiusMeters * SuspensionDistanceFactor * SuspensionTargetPosition;

        private static void ConfigureWheelCollider(WheelCollider wc, RoverConfig cfg)
        {
            float r = cfg.WheelRadiusMeters;
            wc.radius = r;
            wc.mass = Mathf.Max(0.05f, cfg.MassKilograms * 0.05f);
            wc.suspensionDistance = r * SuspensionDistanceFactor;
            wc.forceAppPointDistance = -0.02f;
            wc.center = Vector3.zero;
            wc.wheelDampingRate = 0.02f;
            wc.ConfigureVehicleSubsteps(1f, 12, 12);

            var spring = wc.suspensionSpring;
            float sprungMass = cfg.MassKilograms * 0.25f;
            float weightPerWheel = sprungMass * 9.81f;
            float targetCompression = Mathf.Max(0.001f, wc.suspensionDistance * 0.5f);
            spring.spring = Mathf.Max(50f, weightPerWheel / targetCompression * 4f);
            spring.damper = 2f * Mathf.Sqrt(spring.spring * sprungMass) * 0.7f;
            spring.targetPosition = SuspensionTargetPosition;
            wc.suspensionSpring = spring;

            var fwd = wc.forwardFriction;
            fwd.stiffness = 1.5f;
            wc.forwardFriction = fwd;

            var side = wc.sidewaysFriction;
            side.stiffness = 1.5f;
            wc.sidewaysFriction = side;
        }
    }
}
