using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private Slider _audioSlider;
    [SerializeField] private TextMeshProUGUI _audioText;

    [Header("Mouse Sensitivity Settings")]
    [SerializeField] private Slider _mouseSlider;
    [SerializeField] private TextMeshProUGUI _mouseText;

    [Header("Toggle Settings")]
    [SerializeField] private Toggle _toggleEle;

    [Header("Dropdown Settings")]
    [SerializeField] private TMP_Dropdown _dropDownEle;

    [Header("Button References")]
    [SerializeField] private Button _resetButton;
    [SerializeField] private Button _backButton;

    // Events
    public event Action<float> OnMasterSliderValueChanged;
    public event Action<float> OnMouseSensitivityValueChanged;
    public event Action<bool> OnFullScreenChanged;

    private void Awake()
    {
        if (MissingReferences())
        {
            Debug.LogWarning(
                "SettingPanel: Please assign missing references.",
                this
            );

            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (MissingReferences())
            return;

        InitializeUI();
        AddListeners();
    }

    private void OnDisable()
    {
        RemoveListeners();
    }

    private void InitializeUI()
    {

        // Populate quality dropdown automatically from Project Settings > Quality
        _dropDownEle.ClearOptions();
        _dropDownEle.AddOptions(new List<string>(QualitySettings.names));
        _dropDownEle.SetValueWithoutNotify(QualitySettings.GetQualityLevel());

        // Sync fullscreen toggle with actual screen state
        _toggleEle.SetIsOnWithoutNotify(Screen.fullScreen);

        // Sync text labels with current slider values
        _audioText.text = _audioSlider.value.ToString("0");
        _mouseText.text = _mouseSlider.value.ToString("0");
    }

    private void AddListeners()
    {
        _audioSlider.onValueChanged.AddListener(ValueChanged);
        _mouseSlider.onValueChanged.AddListener(MouseSensitivityChanged);
        _toggleEle.onValueChanged.AddListener(FullscreenChanged);
        _resetButton.onClick.AddListener(ResetSettings);
        _dropDownEle.onValueChanged.AddListener(QualityChanged);
    }

    private void RemoveListeners()
    {
        if (_audioSlider != null)
            _audioSlider.onValueChanged.RemoveListener(ValueChanged);

        if (_mouseSlider != null)
            _mouseSlider.onValueChanged.RemoveListener(MouseSensitivityChanged);

        if (_toggleEle != null)
            _toggleEle.onValueChanged.RemoveListener(FullscreenChanged);

        if (_resetButton != null)
            _resetButton.onClick.RemoveListener(ResetSettings);

        if (_dropDownEle != null)
            _dropDownEle.onValueChanged.RemoveListener(QualityChanged);
    }

    private void ValueChanged(float value)
    {
        OnMasterSliderValueChanged?.Invoke(value);
        _audioText.text = value.ToString("0");
    }

    private void MouseSensitivityChanged(float value)
    {
        OnMouseSensitivityValueChanged?.Invoke(value);
        _mouseText.text = value.ToString("0");
    }

    private void FullscreenChanged(bool value)
    {
        if (value)
        {
            // Switch to Fullscreen using the monitor's native resolution
            Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
        }
        else
        {
            // Switch to Windowed with a smaller resolution so you actually see the window borders
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }

        OnFullScreenChanged?.Invoke(value);
    }


    private void QualityChanged(int value)
    {
        if (value < 0 || value >= QualitySettings.names.Length)
        {
            Debug.LogWarning(
                $"SettingPanel: Invalid quality level index: {value}",
                this
            );
            return;
        }

        QualitySettings.SetQualityLevel(value, true);
    }

    private void ResetSettings()
    {
        _audioSlider.value = 70f;
        _mouseSlider.value = 8f;
        _toggleEle.isOn = false;

        int defaultQualityIndex = Mathf.Clamp(2, 0, QualitySettings.names.Length - 1);
        _dropDownEle.value = defaultQualityIndex;
    }

    private bool MissingReferences()
    {
        return _audioSlider == null ||
               _audioText == null ||
               _mouseSlider == null ||
               _mouseText == null ||
               _toggleEle == null ||
               _dropDownEle == null ||
               _resetButton == null ||
               _backButton == null;
    }
}
