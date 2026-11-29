using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(Toggle))]
public class AboutSkipToggle : MonoBehaviour
{
    public static bool SkipAboutPanel = false;

    [Header("Buttons")]
    [SerializeField] private Button _quitButton;

    private Toggle _toggle;

    // Resets the static bool every time you enter Play Mode (even with Domain Reload disabled)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        SkipAboutPanel = false;
    }

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _toggle.SetIsOnWithoutNotify(SkipAboutPanel);
        _toggle.onValueChanged.AddListener(OnToggleChanged);

        if (_quitButton != null)
            _quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDestroy()
    {
        _toggle.onValueChanged.RemoveListener(OnToggleChanged);

        if (_quitButton != null)
            _quitButton.onClick.RemoveListener(QuitGame);
    }

    private void OnToggleChanged(bool isOn)
    {
        SkipAboutPanel = isOn;
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
