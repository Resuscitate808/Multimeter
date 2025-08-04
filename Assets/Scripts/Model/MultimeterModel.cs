
using Measurement;
using UnityEngine;

namespace Measurement
{
    public enum MeasurementMode
    {
        Neutral,
        Resistance,
        Current,
        VoltageDC,
        VoltageAC
    }
}

public class MultimeterModel : MonoBehaviour
{
    public MeasurementMode Mode { get; set; }

    [SerializeField] private float Resistance = 1000f; // Îì
    [SerializeField] private float Power = 400f;       // Âò
    public MeasurementMode CurrentMode { get; private set; } = MeasurementMode.Neutral;

    public void SetMode(MeasurementMode mode)
    {
        Mode = mode;
    }

    public float GetValue()
    {
        switch (Mode)
        {
            case MeasurementMode.Neutral:
                return 0f;
            case MeasurementMode.Resistance:
                return Resistance;
            case MeasurementMode.Current:
                return Mathf.Sqrt(Power / Resistance); // A = sqrt(P / R)
            case MeasurementMode.VoltageDC:
                return Mathf.Sqrt(Power * Resistance); // V = sqrt(P * R)
            case MeasurementMode.VoltageAC:
                return 0.01f;
            default:
                return 0f;
        }
    }
}