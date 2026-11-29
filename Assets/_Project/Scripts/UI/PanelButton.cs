using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum PanelAction
{
    Open,
    Close,
    Toggle,
    Switch,
    Back
}

[RequireComponent(typeof(Button))]
public class PanelButton : MonoBehaviour
{
    [Header("Panel Settings")]
    [SerializeField] private string _panelID;
    [SerializeField] private PanelAction _action = PanelAction.Toggle;

    [Header("Shortcut (optional)")]
    [SerializeField] private Key _shortcutKey = Key.None;

    private Button _button;

    // panel ID, what to do with it
    public static event Action<string, PanelAction> OnPanelRequested;

    private bool HasInvalidSetup => string.IsNullOrWhiteSpace(_panelID);

    // With Fast Play (no domain reload) static events keep old listeners
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        OnPanelRequested = null;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();

        if (HasInvalidSetup)
            Debug.LogError("PanelButton: Panel ID is empty.", this);
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(RequestPanel);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(RequestPanel);
    }

    private void Update()
    {
        if (_shortcutKey == Key.None || Keyboard.current == null)
            return;

        if (Keyboard.current[_shortcutKey].wasPressedThisFrame)
            RequestPanel();
    }

    private void RequestPanel()
    {
        if (HasInvalidSetup)
            return;

        OnPanelRequested?.Invoke(_panelID, _action);
    }
}