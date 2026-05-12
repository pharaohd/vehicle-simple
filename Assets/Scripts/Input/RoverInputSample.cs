using UnityEngine;

namespace Vehicle.Input
{
    public readonly struct RoverInputSample
    {
        public readonly float Forward;
        public readonly float Turn;

        public RoverInputSample(float forward, float turn)
        {
            Forward = Mathf.Clamp(forward, -1f, 1f);
            Turn = Mathf.Clamp(turn, -1f, 1f);
        }

        public static RoverInputSample Zero => new RoverInputSample(0f, 0f);

        public bool IsActive(float epsilon = 0.01f)
            => Mathf.Abs(Forward) > epsilon || Mathf.Abs(Turn) > epsilon;
    }
}
