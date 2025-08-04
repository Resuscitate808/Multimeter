using Measurement;
using Unity.VisualScripting;
using UnityEngine;

public class DialController : MonoBehaviour
{

    [SerializeField] private Material _defaultMaterial;
    [SerializeField] private Material _highlightMaterial;
    [SerializeField] private Renderer _switchRenderer;

    public MultimeterModel Model;
    public DisplayController Display;

    private float _baseAngle = -43f;
    private int _totalSteps = 5;
    private float _stepAngle = 72f;
    private bool _isHovered = false;
    private int _currentStep = 0;


    void Start()
    {
        _stepAngle = 360f / _totalSteps;
        RotateToStep();
    }

    void Update()
    {
        HandleHover();

        if (!_isHovered) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll > 0f)
        {
            _currentStep = (_currentStep + 1) % _totalSteps;
            ApplyStep();
        }
        else if (scroll < 0f)
        {
            _currentStep = (_currentStep - 1 + _totalSteps) % _totalSteps;
            ApplyStep();
        }
    }

    void ApplyStep()
    {
        RotateToStep();
        Model.SetMode((MeasurementMode)(_currentStep % 5));
        Display.UpdateDisplay();
    }

    void RotateToStep()
    {
        float angle = _baseAngle + _currentStep * _stepAngle;
        gameObject.transform.localRotation = Quaternion.Euler(0, angle, 0);
    }

    void HandleHover()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit) && hit.transform == this.transform)
        {
            _isHovered = true;
            _switchRenderer.material = _highlightMaterial;
        }
        else
        {
            _isHovered = false;
            _switchRenderer.material = _defaultMaterial;
        }
    }
}
