using LibreHardwareMonitor.Hardware;
using Microsoft.Win32;
using System.Globalization;
using System.Text;

namespace VeFMU;

internal sealed class HardwareService : IDisposable
{
    private readonly Computer _computer;

    private readonly Dictionary<string, IControl> _controls =
        [with(StringComparer.OrdinalIgnoreCase)];

    private readonly Dictionary<string, ISensor> _temperatureSensors =
        [with(StringComparer.OrdinalIgnoreCase)];

    private readonly Dictionary<string, float> _lastAppliedSpeeds =
        [with(StringComparer.OrdinalIgnoreCase)];

    private ProfileConfig? _cachedProfile;
    private IHardware[] _activeSensorHardware = [];
    private volatile bool _forceReapply;

    public HardwareService()
    {
        _computer = new Computer
        {
            IsMotherboardEnabled = true,
            IsGpuEnabled = true,
            IsCpuEnabled = true,
            IsControllerEnabled = true
        };

        _computer.Open();
        IndexHardware();

        SystemEvents.PowerModeChanged += OnPowerModeChanged;
    }

    private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume)
            _forceReapply = true;
    }

    public void InvalidateProfileCache() => _cachedProfile = null;

    private void IndexHardware()
    {
        foreach (var hardware in _computer.Hardware)
        {
            CrawlNode(hardware);
        }

        void CrawlNode(IHardware node)
        {
            node.Update();

            foreach (var subHardware in node.SubHardware)
            {
                CrawlNode(subHardware);
            }

            foreach (var sensor in node.Sensors)
            {
                sensor.ValuesTimeWindow = TimeSpan.Zero;

                if (sensor.SensorType == SensorType.Temperature)
                {
                    _temperatureSensors[sensor.Identifier.ToString()] = sensor;
                }

                if (sensor.Control is not null)
                {
                    _controls[sensor.Control.Identifier.ToString()] = sensor.Control;
                }
            }
        }
    }

    private IHardware[] GetRequiredHardware(ProfileConfig profile)
    {
        var hardware = new HashSet<IHardware>();

        foreach (var rule in profile.Fans.Values)
        {
            if (rule.SpeedCurve.Count > 1
                && !string.IsNullOrWhiteSpace(rule.SensorInput)
                && _temperatureSensors.TryGetValue(rule.SensorInput, out var sensor))
            {
                hardware.Add(sensor.Hardware);
            }
        }

        return [.. hardware];
    }

    public void ApplyProfile(ProfileConfig profile)
    {
        bool forceApply = _forceReapply;
        if (forceApply)
            _forceReapply = false;

        if (!ReferenceEquals(profile, _cachedProfile))
        {
            _cachedProfile = profile;
            _activeSensorHardware = GetRequiredHardware(profile);
            forceApply = true;
        }

        foreach (var hardware in _activeSensorHardware)
            hardware.Update();

        foreach (var (fanId, rule) in profile.Fans)
        {
            if (!_controls.TryGetValue(fanId, out var control))
                continue;

            if (CalculateTargetSpeed(fanId, rule) is float targetSpeed)
            {
                targetSpeed = Math.Clamp(
                    targetSpeed,
                    control.MinSoftwareValue,
                    control.MaxSoftwareValue
                );

                if (forceApply
                    || !_lastAppliedSpeeds.TryGetValue(fanId, out float last)
                    || last != targetSpeed)
                {
                    control.SetSoftware(targetSpeed);
                    _lastAppliedSpeeds[fanId] = targetSpeed;
                }
            }
        }
    }

    private float? CalculateTargetSpeed(string fanId, FanRule rule)
    {
        var curve = rule.SpeedCurve;

        // empty curve
        if (curve.Count == 0)
            return null;

        // flat curve
        if (string.IsNullOrWhiteSpace(rule.SensorInput)
            || curve.Count == 1)
            return curve[0][1];

        // no sensor
        if (!_temperatureSensors.TryGetValue(rule.SensorInput, out var sensor))
            throw new InvalidOperationException($"Sensor '{rule.SensorInput}' not found.");

        // empty sensor
        if (!sensor.Value.HasValue)
            return _lastAppliedSpeeds.TryGetValue(fanId, out float lastSpeed)
                ? lastSpeed
                : curve[0][1];

        // actual curve
        float currentTemp = sensor.Value.Value;

        if (currentTemp <= curve[0][0])
            return curve[0][1];

        if (currentTemp >= curve[^1][0])
            return curve[^1][1];

        for (int i = 0; i < curve.Count - 1; i++)
        {
            float t1 = curve[i][0];
            float s1 = curve[i][1];
            float t2 = curve[i + 1][0];
            float s2 = curve[i + 1][1];

            if (currentTemp >= t1 && currentTemp < t2)
            {
                if (rule.IsLinear)
                {
                    float factor = (currentTemp - t1) / (t2 - t1);
                    return s1 + factor * (s2 - s1);
                }

                if (_lastAppliedSpeeds.TryGetValue(fanId, out float lastSpeed)
                    && lastSpeed >= s2
                    && currentTemp > (t2 - rule.HysteresisTemperature))
                    return s2;

                return s1;
            }
        }

        return curve[^1][1];
    }

    public string GenerateDefaultToml()
    {
        var sb = new StringBuilder();

        sb.AppendLine("# --- Available Sensors ---");
        foreach (var (id, sensor) in _temperatureSensors)
            sb.AppendLine(CultureInfo.InvariantCulture,
                $"# {sensor.Hardware.Name} ({sensor.Name}) -> \"{id}\"");
        sb.AppendLine("# -------------------------\n");

        foreach (var (id, control) in _controls)
        {
            var localSensor = _temperatureSensors.Values
                .FirstOrDefault(s => s.Hardware == control.Sensor.Hardware);

            sb.AppendLine(CultureInfo.InvariantCulture,
                $"# {control.Sensor.Hardware.Name} - {control.Sensor.Name}");
            sb.AppendLine(CultureInfo.InvariantCulture,
                $"[Fans.\"{id}\"]");

            if (localSensor is not null)
                sb.AppendLine(CultureInfo.InvariantCulture,
                    $"SensorInput = \"{localSensor.Identifier}\"");

            sb.AppendLine("IsLinear = false");
            sb.AppendLine("HysteresisTemperature = 3.0");
            sb.AppendLine("SpeedCurve = []\n");
        }

        return sb.ToString();
    }

    public void ResetToDefault()
    {
        foreach (var control in _controls.Values)
        {
            control.SetDefault();
        }
    }

    public void Dispose()
    {
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        ResetToDefault();
        _computer.Close();
    }
}
