namespace VeFMU;

public sealed record FanRule(
    List<List<float>> SpeedCurve,
    string? SensorInput = null,
    bool IsLinear = false,
    float HysteresisTemperature = 3.0f
);
