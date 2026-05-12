using UnityEngine;

namespace Vehicle.Rover
{
    public sealed class Rover : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private DifferentialDriveController drive;
        [SerializeField] private SpeedProvider speedProvider;

        public float Speed {
            get
            {
                if(speedProvider!=null)return speedProvider.KilometersPerHour;
                return 0;
            }
    } 

        public void Bind(Rigidbody body, DifferentialDriveController drive, SpeedProvider speedProvider)
        {
            this.body = body;
            this.drive = drive;
            this.speedProvider = speedProvider;
        }
    }
}
