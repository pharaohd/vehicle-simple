using UnityEngine;
using Vehicle.Config;
using Vehicle.Input;

namespace Vehicle.Rover
{
    public sealed class RoverFactory : IRoverFactory
    {
        private readonly IRoverInput input;
        private readonly RoverPrefabs prefabs;

        public RoverFactory(IRoverInput input, RoverPrefabs prefabs)
        {
            this.input = input;
            this.prefabs = prefabs;
        }

        public Rover Create(RoverConfig cfg, Vector3 position, Quaternion rotation)
        {
            var root = new GameObject("Rover");
            float spawnLift = cfg.WheelRadiusMeters + WheelBuilder.ComputeSuspensionRestHang(cfg);

            Vector3 spawnPos = position;
            if (Physics.Raycast(position + Vector3.up * 50f, Vector3.down, out RaycastHit groundHit, 100f))
            {
                spawnPos = new Vector3(position.x, groundHit.point.y, position.z);
            }

            root.transform.SetPositionAndRotation(spawnPos + Vector3.up * spawnLift, rotation);

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = cfg.MassKilograms;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.centerOfMass = new Vector3(0f, -cfg.BodyHeightMeters * 0.4f, 0f);

            var body = BodyBuilder.Build(prefabs.BodyPrefab, cfg);
            if (body != null)
            {
                body.transform.SetParent(root.transform, false);
                body.transform.localPosition = new Vector3(
                    0f,
                    cfg.BodyHeightMeters * 0.5f - WheelBuilder.ComputeSuspensionRestHang(cfg),
                    0f);
            }

            float halfWB = cfg.WheelbaseMeters * 0.5f;
            float halfBW = cfg.BodyWidthMeters * 0.5f;
            float wheelWidth = WheelBuilder.ComputeWheelWidth(cfg);
            const float wheelBodyGap = 0.01f;
            float wheelX = halfBW + wheelBodyGap + wheelWidth * 0.5f;
            float wheelY = 0f;

            var fl = WheelBuilder.Build("Wheel_FL", prefabs.WheelPrefab, cfg);
            var fr = WheelBuilder.Build("Wheel_FR", prefabs.WheelPrefab, cfg);
            var rl = WheelBuilder.Build("Wheel_RL", prefabs.WheelPrefab, cfg);
            var rr = WheelBuilder.Build("Wheel_RR", prefabs.WheelPrefab, cfg);

            fl.transform.SetParent(root.transform, false);
            fr.transform.SetParent(root.transform, false);
            rl.transform.SetParent(root.transform, false);
            rr.transform.SetParent(root.transform, false);

            fl.transform.localPosition = new Vector3(-wheelX, wheelY,  halfWB);
            fr.transform.localPosition = new Vector3( wheelX, wheelY,  halfWB);
            rl.transform.localPosition = new Vector3(-wheelX, wheelY, -halfWB);
            rr.transform.localPosition = new Vector3( wheelX, wheelY, -halfWB);

            var leftMotors = new[]
            {
                fl.GetComponent<WheelMotor>(),
                rl.GetComponent<WheelMotor>()
            };
            var rightMotors = new[]
            {
                fr.GetComponent<WheelMotor>(),
                rr.GetComponent<WheelMotor>()
            };

            var drive = root.AddComponent<DifferentialDriveController>();
            drive.Bind(input, leftMotors, rightMotors);

            var speed = root.AddComponent<SpeedProvider>();

            var rover = root.AddComponent<Rover>();
            rover.Bind(rb, drive, speed);

            return rover;
        }
    }
}
