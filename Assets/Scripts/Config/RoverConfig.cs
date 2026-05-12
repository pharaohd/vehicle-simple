using System;
using UnityEngine;

namespace Vehicle.Config
{
    [Serializable]
    public class RoverConfig
    {
        public const float DefaultWheelDiameterMeters = 0.300f;
        public const float DefaultWheelbaseMeters = 0.900f;
        public const float DefaultMaxRpm = 3500f;
        public const float DefaultBodyLengthMeters = 0.960f;
        public const float DefaultBodyWidthMeters = 0.600f;
        public const float DefaultBodyHeightMeters = 0.300f;
        public const float DefaultMassKilograms = 9f;
        public const float DefaultMotorPowerWatts = 1500f;

        [SerializeField, Min(0.001f)] private float wheelDiameterMeters = DefaultWheelDiameterMeters;
        [SerializeField, Min(0.001f)] private float wheelbaseMeters = DefaultWheelbaseMeters;
        [SerializeField, Min(1f)] private float maxRpm = DefaultMaxRpm;
        [SerializeField, Min(0.001f)] private float bodyLengthMeters = DefaultBodyLengthMeters;
        [SerializeField, Min(0.001f)] private float bodyWidthMeters = DefaultBodyWidthMeters;
        [SerializeField, Min(0.001f)] private float bodyHeightMeters = DefaultBodyHeightMeters;
        [SerializeField, Min(0.001f)] private float massKilograms = DefaultMassKilograms;
        [SerializeField, Min(0.001f)] private float motorPowerWatts = DefaultMotorPowerWatts;

        public float WheelDiameterMeters
        {
            get => wheelDiameterMeters;
            set => wheelDiameterMeters = Mathf.Max(0.001f, value);
        }

        public float WheelbaseMeters
        {
            get => wheelbaseMeters;
            set => wheelbaseMeters = Mathf.Max(0.001f, value);
        }

        public float MaxRpm
        {
            get => maxRpm;
            set => maxRpm = Mathf.Max(1f, value);
        }

        public float BodyLengthMeters
        {
            get => bodyLengthMeters;
            set => bodyLengthMeters = Mathf.Max(0.001f, value);
        }

        public float BodyWidthMeters
        {
            get => bodyWidthMeters;
            set => bodyWidthMeters = Mathf.Max(0.001f, value);
        }

        public float BodyHeightMeters
        {
            get => bodyHeightMeters;
            set => bodyHeightMeters = Mathf.Max(0.001f, value);
        }

        public float MassKilograms
        {
            get => massKilograms;
            set => massKilograms = Mathf.Max(0.001f, value);
        }

        public float MotorPowerWatts
        {
            get => motorPowerWatts;
            set => motorPowerWatts = Mathf.Max(0.001f, value);
        }

        public float WheelRadiusMeters => WheelDiameterMeters * 0.5f;
    }
}
