using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class PlayerDeathController : MonoBehaviour
{
    [Header("Player Death Settings")]
    [SerializeField] private GameObject _deathPanel;
    [SerializeField] private CanvasGroup _deathCanvasGroup;
    [SerializeField] private Health _health;
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private PlayerShooting _playerShooting;
    [SerializeField] private BulletPool _bulletPool;
    [SerializeField] private AmmoInventory _playerAmmo;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private CameraController _cameraController;



    [Header("Respawn Settings")]
    [SerializeField] private Transform _spawnPoint;
    [SerializeField, Min(0f)] private float _waitDuration = 5f;
    [SerializeField, Min(0f)] private float _immunityDuration = 2f;

    [Header("Countdown UI")]
    [SerializeField] private TMP_Text _countdownText;
    [SerializeField] private Image _countdownFill;

    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float _fadeDuration = 0.5f;

    private Coroutine _respawnCoroutine;

    private void Awake()
    {
        if (IsValidSetup())
        {
            Debug.LogError("PlayerDeathController: Missing references!", this);
            enabled = false;
            return;
        }

        _deathPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnDied += PlayerDied;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnDied -= PlayerDied;

        if (_respawnCoroutine != null)
        {
            StopCoroutine(_respawnCoroutine);
            _respawnCoroutine = null;
        }

        _deathCanvasGroup?.DOKill();
    }

    private void PlayerDied()
    {
        // Wait one frame so ScoreManager can update the match status.
        _respawnCoroutine = StartCoroutine(HandlePlayerDeath());
    }

    private IEnumerator HandlePlayerDeath()
    {
        yield return null;

        if (_scoreManager.MatchFinished)
        {
            _respawnCoroutine = null;
            yield break;
        }

        // Disable player controls.
        _playerMovement.enabled = false;
        _bulletPool.enabled = false;
        _playerShooting.enabled = false;
        _cameraController.enabled = false;
        AudioListener.pause = false;

        // Show death panel.
        _deathPanel.SetActive(true);

        _deathCanvasGroup.DOKill();
        _deathCanvasGroup.alpha = 0f;

        _deathCanvasGroup
            .DOFade(1f, _fadeDuration)
            .SetEase(Ease.OutSine)
            .SetUpdate(true);

        yield return StartCoroutine(StartCounter());

        _respawnCoroutine = null;
    }

    private IEnumerator StartCounter()
    {
        float elapsedTime = 0f;

        while (elapsedTime < _waitDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float remainingTime = Mathf.Max(0f, _waitDuration - elapsedTime);

            _countdownText.text = Mathf.CeilToInt(remainingTime).ToString();

            _countdownFill.fillAmount =
                _waitDuration > 0f ? remainingTime / _waitDuration : 0f;

            yield return null;
        }

        _countdownText.text = "0";
        _countdownFill.fillAmount = 0f;

        yield return StartCoroutine(RespawnPlayer());
    }

    private IEnumerator FadeOutDeathPanel()
    {
        yield return _deathCanvasGroup
            .DOFade(0f, _fadeDuration)
            .SetEase(Ease.InSine)
            .SetUpdate(true)
            .WaitForCompletion();

        _deathPanel.SetActive(false);
    }

    private IEnumerator RespawnPlayer()
    {
        // Fade out the death screen first.
        yield return StartCoroutine(FadeOutDeathPanel());

        // Return player to spawn position.
        transform.SetPositionAndRotation(
            _spawnPoint.position,
            _spawnPoint.rotation
        );

        // Restore health and ammo.
        _health.ResetHealth();
        _playerAmmo.ResetAmmo();

        // Enable temporary immunity.
        _health.EnableInvulnerability(_immunityDuration);

        // Restore player controls.
        _playerMovement.enabled = true;
        _bulletPool.enabled = true;
        _playerShooting.enabled = true;
        _cameraController.enabled = true;
        AudioListener.pause = false;
    }

    private bool IsValidSetup()
    {
        return _deathPanel == null ||
               _deathCanvasGroup == null ||
               _health == null ||
               _playerMovement == null ||
               _bulletPool == null ||
               _playerShooting == null ||
               _scoreManager == null ||
               _playerAmmo == null ||
               _spawnPoint == null ||
               _cameraController == null ||
               _countdownText == null ||
               _countdownFill == null;
    }
}
