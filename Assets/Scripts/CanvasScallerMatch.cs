using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Core
{

    public class CanvasScallerMatch : MonoBehaviour
    {
        [SerializeField] private CanvasScaler _canvasScaler;

        private int _height;
        private int _width;
        private void OnValidate()
        {
            if (_canvasScaler == null)
                _canvasScaler = GetComponent<CanvasScaler>();
        }

        void Start()
        {
            int _height = Screen.currentResolution.height;
            int _width = Screen.currentResolution.width;

            FixScale();
        }


        void Update()
        {
            int height = Camera.main.scaledPixelHeight;
            int width = Camera.main.scaledPixelWidth;
            if (_height != height || _width != width)
            {
                _height = height;
                _width = width;
                FixScale();
            }
        }
        float _delta;
        private void FixScale()
        {
            float match = _canvasScaler.matchWidthOrHeight;
            _delta = (float)_height / (float)_width;
            match = 0.5f;

            if (_delta > 0.6f)
                match = 0f;


            if (_delta < 0.4f)
                match = 1.5f;
            else if (_delta < 0.52f)
                match = 1;
            else if (_delta < 0.53f)
                match = 0.9f;

            match = Mathf.Clamp(match, 0f, 2f);
            _canvasScaler.matchWidthOrHeight = match;
        }
    }
}