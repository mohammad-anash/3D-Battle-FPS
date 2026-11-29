using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PanelManager : MonoBehaviour
{
    [System.Serializable]
    public class PanelEntry
    {
        [SerializeField] private string _panelID;
        [SerializeField] private GameObject _panel;
        [Tooltip("Open this panel when the scene starts.")]
        [SerializeField] private bool _openOnStart;
        [Tooltip("Freeze the game while this panel is open (pause menu, ending screen).")]
        [SerializeField] private bool _pausesGame;
        [Tooltip("Game over screens: nothing can close it or open another panel over it.")]
        [SerializeField] private bool _isFinal;

        [Tooltip("If true, pressing the close key (Escape) will NOT close this panel.")]
        [SerializeField] private bool _ignoreCloseKey;

        private UIPanel _animated;

        public string PanelID => _panelID;
        public GameObject Panel => _panel;
        public bool OpenOnStart => _openOnStart;
        public bool PausesGame => _pausesGame;
        public bool IsFinal => _isFinal;
        public bool IgnoreCloseKey => _ignoreCloseKey;

        // If the panel has a UIPanel component it fades and zooms, otherwise it just switches on and off
        public void CacheComponents()
        {
            _animated = _panel != null ? _panel.GetComponent<UIPanel>() : null;
        }

        public void Show()
        {
            if (_panel == null) return;

            if (_animated != null)
                _animated.Show();
            else
                _panel.SetActive(true);
        }

        public void Hide()
        {
            if (_panel == null)
            {
                Debug.LogError($"PanelManager: Panel '{_panelID}' is missing!");
                return;
            }

            if (_animated != null)
                _animated.Hide();
            else
                _panel.SetActive(false);
        }

        public void HideImmediate()
        {
            if (_animated != null)
                _animated.HideImmediate();
            else
                _panel.SetActive(false);
        }
    }

    [Header("Panel References")]
    [SerializeField] private List<PanelEntry> _panels = new();

    [Header("Input")]
    [SerializeField] private Key _closeKey = Key.Escape;

    [Header("Optional")]
    [Tooltip("If set, a pausing panel can't be opened while the player is dead.")]
    [SerializeField] private Health _playerHealth;

    private readonly Dictionary<string, PanelEntry> _panelDictionary = new();
    private PanelEntry _currentEntry;
    private Stack<PanelEntry> _panelHistory = new();

    private void Awake()
    {
        foreach (PanelEntry entry in _panels)
        {
            if (string.IsNullOrWhiteSpace(entry.PanelID) || entry.Panel == null)
            {
                Debug.LogError("PanelManager: Invalid panel entry!", this);
                continue;
            }

            if (!_panelDictionary.TryAdd(entry.PanelID, entry))
            {
                Debug.LogError($"PanelManager: Duplicate Panel ID: {entry.PanelID}", this);
                continue;
            }

            entry.CacheComponents();

            if (entry.OpenOnStart && _currentEntry == null)
            {
                entry.Show();
                _currentEntry = entry;

                if (entry.PausesGame)
                    Time.timeScale = 0f;

                CursorState.ShowCursor();
            }
            else
            {
                entry.HideImmediate();
            }
        }

        if (_currentEntry == null)
            CursorState.HideCursor();
    }

    private void OnEnable()
    {
        PanelButton.OnPanelRequested += HandlePanelRequest;
    }

    private void OnDisable()
    {
        PanelButton.OnPanelRequested -= HandlePanelRequest;
    }

    private void Update()
    {
        if (_currentEntry == null || _closeKey == Key.None || Keyboard.current == null)
            return;

        // Prevent Escape from closing protected panels like MainMenu
        if (_currentEntry.IgnoreCloseKey)
            return;

        if (Keyboard.current[_closeKey].wasPressedThisFrame)
            GoBack();
    }

    // Other scripts can open a panel by its ID, without a button
    public void RequestPanel(string panelID, PanelAction action)
    {
        HandlePanelRequest(panelID, action);
    }

    private void HandlePanelRequest(string panelID, PanelAction action)
    {
        if (panelID == "About" && AboutSkipToggle.SkipAboutPanel)
        {
            if (_currentEntry != null)
                ClosePanel(_currentEntry);
            return;
        }

        if (!_panelDictionary.TryGetValue(panelID, out PanelEntry entry))
        {
            Debug.LogError($"PanelManager: Panel '{panelID}' not found!", this);
            return;
        }

        // Nothing can replace a final panel
        if (_currentEntry != null && _currentEntry.IsFinal && _currentEntry != entry && action != PanelAction.Switch)
        {
            return;
        }

        switch (action)
        {
            case PanelAction.Open:
                OpenPanel(entry);
                break;

            case PanelAction.Close:
                ClosePanel(entry);
                break;

            case PanelAction.Back:
                GoBack();
                break;

            case PanelAction.Switch:
                SwitchPanels(entry);
                break;

            case PanelAction.Toggle:
                if (_currentEntry == entry)
                    ClosePanel(entry);
                else
                    OpenPanel(entry);
                break;
        }
    }

    private void OpenPanel(PanelEntry entry)
    {
        if (_currentEntry == entry)
            return;

        if (_currentEntry != null && _currentEntry.PanelID == "MainMenu" && entry.PanelID == "Pause")
            return;

        if (_currentEntry != null)
            _panelHistory.Push(_currentEntry);

        // The player may be dead when the match ends, so a final panel skips this check
        if (entry.PausesGame && !entry.IsFinal &&
            _playerHealth != null && _playerHealth.CurrentHealth <= 0)
        {
            return;
        }

        if (_currentEntry != null)
            HideCurrentPanel();

        entry.Show();
        _currentEntry = entry;

        if (entry.PausesGame)
            Time.timeScale = 0f;

        // A free cursor means "a menu is open", so the camera and gun stop
        CursorState.ShowCursor();
    }

    private void ClosePanel(PanelEntry entry)
    {
        if (_currentEntry != entry || entry.IsFinal)
            return;

        HideCurrentPanel();
        CursorState.HideCursor();
    }

    private void SwitchPanels(PanelEntry entry)
    {
        if (_currentEntry == entry)
            return;

        if (_currentEntry != null)
            _currentEntry.HideImmediate();

        entry.Show();

        _currentEntry = entry;

        Time.timeScale = entry.PausesGame ? 0f : 1f;

        CursorState.ShowCursor();
    }

    private void GoBack()
    {
        if (_panelHistory.Count == 0)
        {
            ClosePanel(_currentEntry);
            return;
        }

        PanelEntry previousPanel = _panelHistory.Pop();

        SwitchPanels(previousPanel);
    }

    private void HideCurrentPanel()
    {
        _currentEntry.Hide();

        if (_currentEntry.PausesGame)
            Time.timeScale = 1f;

        _currentEntry = null;
    }

    private void OnDestroy()
    {
        // A reloaded scene must never start frozen
        Time.timeScale = 1f;
    }
}
