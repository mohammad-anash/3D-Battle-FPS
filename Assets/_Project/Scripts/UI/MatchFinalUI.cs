using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MatchFinalUI : MonoBehaviour
{
    [Header("UI Element References")]
    [SerializeField] private Image _resultIcon;
    [SerializeField] private TMP_Text _resultText;

    [Header("Statistics References")]
    [SerializeField] private TMP_Text _playerKill;
    [SerializeField] private TMP_Text _enemyKill;
    [SerializeField] private TMP_Text _statisticsHeader;

    [SerializeField] private Image _statisticsBackground;
    [SerializeField] private Image _playerStateRow;
    [SerializeField] private Image _enemyStateRow;

    [Header("Panel References")]
    [SerializeField] private Image _dialogBackground;
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private PanelManager _panelManager;

    [Header("Victory Data")]
    [SerializeField] private Sprite _victoryIcon;
    [SerializeField] private string _victoryText = "VICTORY";

    [SerializeField] private Color _victoryColor = new Color(0.20f, 0.91f, 0.47f);
    [SerializeField] private Color _victoryBackground = new Color(0.06f, 0.13f, 0.10f);
    [SerializeField] private Color _victoryStatistics = new Color(0.09f, 0.15f, 0.13f);
    [SerializeField] private Color _victoryRowColor = new Color(0.12f, 0.28f, 0.20f);
    [SerializeField] private Color _victoryEnemyRow = new Color(0.19f, 0.24f, 0.22f);
    [SerializeField] private Color _victoryHeaderColor = new Color(0.65f, 0.78f, 0.70f);

    [Header("Victory Button Colors")]
    [SerializeField] private Color _victoryNormal = new Color(0.09f, 0.48f, 0.20f, 1f);
    [SerializeField] private Color _victoryHighlighted = new Color(0.15f, 0.65f, 0.29f, 1f);
    [SerializeField] private Color _victoryPressed = new Color(0.05f, 0.32f, 0.13f, 1f);
    [SerializeField] private Color _victorySelected = new Color(0.15f, 0.65f, 0.29f, 1f);

    [Header("Defeat Data")]
    [SerializeField] private Sprite _defeatIcon;
    [SerializeField] private string _defeatText = "DEFEAT";

    [SerializeField] private Color _defeatColor = new Color(0.95f, 0.25f, 0.25f);
    [SerializeField] private Color _defeatBackground = new Color(0.16f, 0.06f, 0.07f);
    [SerializeField] private Color _defeatStatistics = new Color(0.20f, 0.09f, 0.10f);
    [SerializeField] private Color _defeatRowColor = new Color(0.30f, 0.12f, 0.12f);
    [SerializeField] private Color _defeatEnemyRow = new Color(0.24f, 0.19f, 0.19f);
    [SerializeField] private Color _defeatHeaderColor = new Color(0.82f, 0.65f, 0.65f);

    [Header("Defeat Button Colors")]
    [SerializeField] private Color _defeatNormal = new Color(0.65f, 0.12f, 0.15f, 1f);
    [SerializeField] private Color _defeatHighlighted = new Color(0.85f, 0.20f, 0.23f, 1f);
    [SerializeField] private Color _defeatPressed = new Color(0.42f, 0.06f, 0.09f, 1f);
    [SerializeField] private Color _defeatSelected = new Color(0.85f, 0.20f, 0.23f, 1f);

    [Header("Score Reference")]
    [SerializeField] private ScoreManager _scoreManager;

    private const string END_SCREEN_ID = "EndScreen";

    private float _delayBeforeEndScreen = 0.5f;

    private Coroutine _coroutine;

    private int _currentPlayerKills;
    private int _currentEnemyKills;

    private void Awake()
    {
        if (!ValidateReferences())
        {
            Debug.LogError(
                "MatchFinalUI: Please assign all required references!",
                this
            );

            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_scoreManager == null)
            return;

        _scoreManager.OnScoreUpdated += UpdateKillText;
        _scoreManager.OnRoundsComplete += ShowResult;

        _scoreManager.PublishCurrentScore();
    }

    private void OnDisable()
    {
        if (_scoreManager == null)
            return;

        _scoreManager.OnRoundsComplete -= ShowResult;
        _scoreManager.OnScoreUpdated -= UpdateKillText;
    }

    private void ShowResult(int playerKills, int enemyKills)
    {
        if (playerKills >= 5)
            ShowVictory();
        else
            ShowDefeat();
    }

    private void UpdateKillText(int playerKills, int enemyKills)
    {
        _currentPlayerKills = playerKills;
        _currentEnemyKills = enemyKills;

        _playerKill.text = _currentPlayerKills.ToString("00");
        _enemyKill.text = _currentEnemyKills.ToString("00");
    }

    public void ShowVictory()
    {
        _resultIcon.sprite = _victoryIcon;
        _resultText.text = _victoryText;

        ApplyTheme(
            _victoryBackground,
            _victoryStatistics,
            _victoryRowColor,
            _victoryEnemyRow,
            _victoryColor,
            _victoryHeaderColor
        );

        ApplyButtonTheme(
            _victoryNormal,
            _victoryHighlighted,
            _victoryPressed,
            _victorySelected
        );

        UpdateKillText(_currentPlayerKills, _currentEnemyKills);

        _coroutine = StartCoroutine(StartDelay());
    }

    public void ShowDefeat()
    {
        _resultIcon.sprite = _defeatIcon;
        _resultText.text = _defeatText;

        ApplyTheme(
            _defeatBackground,
            _defeatStatistics,
            _defeatRowColor,
            _defeatEnemyRow,
            _defeatColor,
            _defeatHeaderColor
        );

        ApplyButtonTheme(
            _defeatNormal,
            _defeatHighlighted,
            _defeatPressed,
            _defeatSelected
        );

        UpdateKillText(_currentPlayerKills, _currentEnemyKills);

        _coroutine = StartCoroutine(StartDelay());
    }

    private void ApplyTheme(
        Color background,
        Color statistics,
        Color playerRow,
        Color enemyRow,
        Color accent,
        Color headerColor)
    {
        _dialogBackground.color = background;
        _statisticsBackground.color = statistics;

        _playerStateRow.color = playerRow;
        _enemyStateRow.color = enemyRow;

        _resultIcon.color = accent;
        _resultText.color = accent;

        _playerKill.color = accent;

        _statisticsHeader.color = headerColor;
    }

    private void ApplyButtonTheme(
        Color normal,
        Color highlighted,
        Color pressed,
        Color selected)
    {
        ColorBlock colors = _mainMenuButton.colors;

        colors.normalColor = normal;
        colors.highlightedColor = highlighted;
        colors.pressedColor = pressed;
        colors.selectedColor = selected;
        colors.disabledColor = Color.gray;

        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.15f;

        _mainMenuButton.colors = colors;

        if (_mainMenuButton.targetGraphic != null)
        {
            _mainMenuButton.targetGraphic.CrossFadeColor(
                normal,
                0f,
                true,
                true
            );
        }
    }

    private IEnumerator StartDelay()
    {
        yield return new WaitForSecondsRealtime(_delayBeforeEndScreen);

        _panelManager.RequestPanel(END_SCREEN_ID, PanelAction.Open);

        _coroutine = null;
    }


    private void OnDestroy()
    {

        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private bool ValidateReferences()
    {
        return _resultIcon != null &&
               _resultText != null &&
               _playerKill != null &&
               _enemyKill != null &&
               _statisticsHeader != null &&
               _statisticsBackground != null &&
               _playerStateRow != null &&
               _enemyStateRow != null &&
               _dialogBackground != null &&
               _mainMenuButton != null &&
               _panelManager != null &&
               _victoryIcon != null &&
               _defeatIcon != null &&
               _scoreManager != null;
    }
}
