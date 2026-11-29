using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TMP_Text _playerDeathText;
    [SerializeField] private TMP_Text _playerKillText;
    [SerializeField] private TMP_Text _enemyDeathText;
    [SerializeField] private TMP_Text _enemyKillText;

    [Header("Health References")]
    [SerializeField] private Health _playerHealth;
    [SerializeField] private Health _enemyHealth;

    [Header("Match Settings")]
    [SerializeField, Min(1)] private int _winningKillTarget = 5;

    private int _playerDeaths;
    private int _playerKills;
    private int _enemyDeaths;
    private int _enemyKills;
    private bool _matchFinished;


    public bool MatchFinished => _matchFinished;
    public event Action<int, int> OnScoreUpdated;
    public event Action<int, int> OnRoundsComplete;

    private void Awake()
    {
        if (Validate())
        {
            Debug.LogError("ScoreManager: Please assign all missing references!", this);
            enabled = false;
            return;
        }

        UpdateScoreUI();
    }

    private void OnEnable()
    {
        if (_playerHealth != null)
            _playerHealth.OnDied += OnPlayerDied;

        if (_enemyHealth != null)
            _enemyHealth.OnDied += OnEnemyDied;
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
            _playerHealth.OnDied -= OnPlayerDied;

        if (_enemyHealth != null)
            _enemyHealth.OnDied -= OnEnemyDied;
    }

    private void OnPlayerDied()
    {
        UpdateScore(true);
    }

    private void OnEnemyDied()
    {
        UpdateScore(false);
    }

    private void UpdateScore(bool playerDied)
    {
        if (_matchFinished)
            return;

        if (playerDied)
        {
            _playerDeaths++;
            _enemyKills++;
        }
        else
        {
            _enemyDeaths++;
            _playerKills++;
        }

        UpdateScoreUI();

        if (_playerKills >= _winningKillTarget ||
            _enemyKills >= _winningKillTarget)
        {
            _matchFinished = true;
            OnRoundsComplete?.Invoke(_playerKills, _enemyKills);
        }
    }

    private void UpdateScoreUI()
    {
        _playerDeathText.text = $"{_playerDeaths:00}";
        _playerKillText.text = $"{_playerKills:00}";

        _enemyDeathText.text = $"{_enemyDeaths:00}";
        _enemyKillText.text = $"{_enemyKills:00}";

        OnScoreUpdated?.Invoke(_playerKills, _enemyKills);
    }

    public void PublishCurrentScore()
    {
        OnScoreUpdated?.Invoke(_playerKills, _enemyKills);
    }

    private bool Validate()
    {
        return _playerDeathText == null ||
               _playerKillText == null ||
               _enemyDeathText == null ||
               _enemyKillText == null ||
               _playerHealth == null ||
               _enemyHealth == null;
    }
}
