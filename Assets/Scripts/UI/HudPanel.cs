using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Vehicle.UI
{
    public sealed class HudPanel : MonoBehaviour
    {
        [SerializeField] private Text speedText;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button reconfigureButton;

        [Inject] private AppFlowController flow;

        private void Awake()
        {
            if (resetButton != null) resetButton.onClick.AddListener(OnReset);
            if (reconfigureButton != null) reconfigureButton.onClick.AddListener(OnReconfigure);
        }

        private void OnDestroy()
        {
            if (resetButton != null) resetButton.onClick.RemoveListener(OnReset);
            if (reconfigureButton != null) reconfigureButton.onClick.RemoveListener(OnReconfigure);
        }

        private void Update()
        {
            if (speedText == null) return;
            float kmh = flow != null ? flow.CurrentSpeedKmh : 0f;
            speedText.text = $"{kmh:0.0} km/h";
        }

        private void OnReset() => flow.ResetRover();
        private void OnReconfigure() => flow.Reconfigure();
    }
}
