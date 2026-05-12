using UnityEngine;
using Vehicle.Config;
using Vehicle.Rover;
using Vehicle.Spawn;
using Zenject;

namespace Vehicle.UI
{
    public sealed class AppFlowController : MonoBehaviour
    {
        public enum State { Configuring, Driving }

        [SerializeField] private GameObject configPanelRoot;
        [SerializeField] private GameObject hudPanelRoot;

        [Inject] private RoverConfig config;
        [Inject] private IRoverFactory roverFactory;
        [Inject] private SpawnPoint spawnPoint;

        private Rover.Rover currentRover;

        public State Current { get; private set; } = State.Configuring;

        public float CurrentSpeedKmh
            => currentRover != null 
                ? currentRover.Speed
                : 0f;

        public Rover.Rover CurrentRover => currentRover;

        private void Start() => EnterConfiguring();

        public void StartDriving()
        {
            DestroyRoverIfAny();
            currentRover = roverFactory.Create(config, spawnPoint.transform.position, spawnPoint.transform.rotation);
            Current = State.Driving;
            ShowPanels(configActive: false, hudActive: true);
        }

        public void ResetRover()
        {
            if (Current != State.Driving) return;
            DestroyRoverIfAny();
            currentRover = roverFactory.Create(config, spawnPoint.transform.position, spawnPoint.transform.rotation);
        }

        public void Reconfigure()
        {
            DestroyRoverIfAny();
            EnterConfiguring();
        }

        private void EnterConfiguring()
        {
            Current = State.Configuring;
            ShowPanels(configActive: true, hudActive: false);
        }

        private void ShowPanels(bool configActive, bool hudActive)
        {
            if (configPanelRoot != null) configPanelRoot.SetActive(configActive);
            if (hudPanelRoot != null) hudPanelRoot.SetActive(hudActive);
        }

        private void DestroyRoverIfAny()
        {
            if (currentRover != null)
            {
                Destroy(currentRover.gameObject);
                currentRover = null;
            }
        }
    }
}
