using System;
using UnityEngine;
using TMPro;
using Measurement;

public class DisplayController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resistanceTextUI;
    [SerializeField] private TextMeshProUGUI _amperTextUI_3;
    [SerializeField] private TextMeshProUGUI _voltageACTextUI;
    [SerializeField] private TextMeshProUGUI _voltageDCTextUI; //постоянное

    public MultimeterModel Model;
    public TextMeshPro DisplayText3D;

    public void UpdateDisplay()
    {
        if (Model == null)
            return;

        float mainValue = Model.GetValue();
        string mainText = mainValue.ToString("F2");

        if (DisplayText3D != null)
            DisplayText3D.text = mainText;

        ResetValues();

        switch (Model.Mode)
        {
            case MeasurementMode.Neutral:
                break;

            case MeasurementMode.VoltageAC:
                if (_voltageACTextUI != null)
                    _voltageACTextUI.text = $"~: {Model.GetValue():F2} V~";
                break;

            case MeasurementMode.Current:
                if (_amperTextUI_3 != null)
                    _amperTextUI_3.text = $"I: {Model.GetValue():F2} A";
                break;

            case MeasurementMode.Resistance:
                if (_resistanceTextUI != null)
                    _resistanceTextUI.text = $"R: {Model.GetValue():F2} Ω";
                break;

            case MeasurementMode.VoltageDC:
                if (_voltageDCTextUI != null)
                    _voltageDCTextUI.text = $"U: {Model.GetValue():F2} V";
                break;
        }
    }

    private void ResetValues()
    {
        try
        {
            string empty = "0";
            _amperTextUI_3.text = $"I: {empty}";
            _voltageACTextUI.text = $"~: {empty}";
            _resistanceTextUI.text = $"R: {empty}";
            _voltageDCTextUI.text = $"U: {empty}";
        }
        catch (Exception ex)
        {
            Debug.LogError("ResetValues " + ex);
        }
    }
}