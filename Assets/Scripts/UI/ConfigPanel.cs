using UnityEngine;
using UnityEngine.UI;
using Vehicle.Config;
using Zenject;

namespace Vehicle.UI
{
    public sealed class ConfigPanel : MonoBehaviour
    {
        [SerializeField] private InputField wheelDiameterMm;
        [SerializeField] private InputField wheelbaseMm;
        [SerializeField] private InputField maxRpm;
        [SerializeField] private InputField bodyLengthMm;
        [SerializeField] private InputField bodyWidthMm;
        [SerializeField] private InputField bodyHeightMm;
        [SerializeField] private InputField massKg;

  
        [SerializeField] private Button startButton;

        [Inject] private RoverConfig config;
        [Inject] private AppFlowController flow;

        private void Awake()
        {
            if (startButton != null) startButton.onClick.AddListener(OnStart);
        }

        private void OnEnable() => PullFromConfig();

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(OnStart);
        }

        private void PullFromConfig()
        {
            if (config == null) return;
            SetField(wheelDiameterMm, config.WheelDiameterMeters * 1000f);
            SetField(wheelbaseMm, config.WheelbaseMeters * 1000f);
            SetField(maxRpm, config.MaxRpm);
            SetField(bodyLengthMm, config.BodyLengthMeters * 1000f);
            SetField(bodyWidthMm, config.BodyWidthMeters * 1000f);
            SetField(bodyHeightMm, config.BodyHeightMeters * 1000f);
            SetField(massKg, config.MassKilograms);
        }

        private void OnStart()
        {
            if (!TryReadAll(out string error))
            {
                Debug.LogWarning($"[ConfigPanel] Invalid input: {error}");
                return;
            }
            flow.StartDriving();
        }

        private bool TryReadAll(out string error)
        {
            error = null;
            if (!ReadMm(wheelDiameterMm, out float wd) || wd <= 0) { error = "wheel diameter"; return false; }
            if (!ReadMm(wheelbaseMm, out float wb) || wb <= 0) { error = "wheelbase"; return false; }
            if (!ReadFloat(maxRpm, out float rpm) || rpm <= 0) { error = "max rpm"; return false; }
            if (!ReadMm(bodyLengthMm, out float bl) || bl <= 0) { error = "body length"; return false; }
            if (!ReadMm(bodyWidthMm, out float bwd) || bwd <= 0) { error = "body width"; return false; }
            if (!ReadMm(bodyHeightMm, out float bh) || bh <= 0) { error = "body height"; return false; }
            if (!ReadFloat(massKg, out float m) || m <= 0) { error = "mass"; return false; }

            config.WheelDiameterMeters = wd;
            config.WheelbaseMeters = wb;
            config.MaxRpm = rpm;
            config.BodyLengthMeters = bl;
            config.BodyWidthMeters = bwd;
            config.BodyHeightMeters = bh;
            config.MassKilograms = m;
            return true;
        }

        private static bool ReadMm(InputField field, out float meters)
        {
            meters = 0f;
            if (field == null) return false;
            if (!float.TryParse(field.text, System.Globalization.NumberStyles.Float,
                                 System.Globalization.CultureInfo.InvariantCulture, out float mm))
                return false;
            meters = mm * 0.001f;
            return true;
        }

        private static bool ReadFloat(InputField field, out float value)
        {
            value = 0f;
            if (field == null) return false;
            return float.TryParse(field.text, System.Globalization.NumberStyles.Float,
                                   System.Globalization.CultureInfo.InvariantCulture, out value);
        }

        private static void SetField(InputField field, float value)
        {
            if (field == null) return;
            field.text = value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
