using UnityEngine;

public class HealthRegenerator : MonoBehaviour
{
    [Header("Health Regeneration Configuration")]
    [SerializeField, Min(0)] private int _healthThreshold = 100;
    [SerializeField, Min(0f)] private float _regenerationRate = 10f;
    [SerializeField, Min(0f)] private float _regenerationDelay = 3f;
    [SerializeField, Min(0)] private int _regenerationLimit = 100;

    [Header("Regeneration Stages")]
    [SerializeField]
    private float[] _stagePercentages =
    {
        0.25f,
        0.35f,
        0.40f
    };

    [SerializeField, Min(0f)] private float _stagePause = 0.5f;

    [Header("References")]
    [SerializeField] private Health _health;

    private float _timer;
    private float _stageTimer;
    private float _stageHealAccumulator;

    private int _currentStage;
    private int _currentStageTarget;
    private int[] _stageHealingAmounts = new int[3];

    private bool _isRegenerating;

    private void Awake()
    {
        if (_health == null)
        {
            Debug.LogWarning(
                "HealthRegenerator: Please assign required references!",
                this
            );

            enabled = false;
            return;
        }

        if (_stagePercentages == null ||
            _stagePercentages.Length != 3)
        {
            Debug.LogError(
                "HealthRegenerator: Exactly 3 stage percentages are required!",
                this
            );

            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_health == null) return;

        _health.OnDamaged += RegenerateHealth;
        _health.OnDied += StopRegeneration;
    }

    private void OnDisable()
    {
        if (_health == null) return;

        _health.OnDamaged -= RegenerateHealth;
        _health.OnDied -= StopRegeneration;
    }

    private void Update()
    {
        if (_health.CurrentHealth <= 0)
            return;

        if (_health.CurrentHealth >= _regenerationLimit)
        {
            StopRegeneration();
            return;
        }

        if (!_isRegenerating)
        {
            _timer += Time.deltaTime;

            if (_health.CurrentHealth < _healthThreshold &&
                _timer >= _regenerationDelay)
            {
                StartRegeneration();
            }
        }

        if (_isRegenerating)
        {
            Regenerate();
        }
    }

    private void RegenerateHealth(int dmg)
    {
        _timer = 0f;
        StopRegeneration();
    }

    private void StartRegeneration()
    {
        CalculateStageHealing();

        _currentStage = 0;
        _stageTimer = 0f;
        _stageHealAccumulator = 0f;

        _currentStageTarget = _stageHealingAmounts[0];

        _isRegenerating = true;
    }

    private void CalculateStageHealing()
    {
        int missingHealth =
            _regenerationLimit - _health.CurrentHealth;

        int previousTotal = 0;

        for (int i = 0; i < _stageHealingAmounts.Length; i++)
        {
            int cumulativeTarget = Mathf.RoundToInt(
                missingHealth * GetCumulativePercentage(i)
            );

            _stageHealingAmounts[i] =
                cumulativeTarget - previousTotal;

            previousTotal = cumulativeTarget;
        }

        // Ensure the final stage restores all remaining health.
        _stageHealingAmounts[2] = missingHealth -
            _stageHealingAmounts[0] -
            _stageHealingAmounts[1];
    }

    private float GetCumulativePercentage(int stage)
    {
        float total = 0f;

        for (int i = 0; i <= stage; i++)
        {
            total += _stagePercentages[i];
        }

        return total;
    }

    private void Regenerate()
    {
        if (_currentStage >= _stageHealingAmounts.Length)
        {
            StopRegeneration();
            return;
        }

        if (_currentStageTarget <= 0)
        {
            CompleteStage();
            return;
        }

        _stageHealAccumulator +=
            _regenerationRate * Time.deltaTime;

        int healAmount =
            Mathf.FloorToInt(_stageHealAccumulator);

        if (healAmount > 0)
        {
            int remainingStageHealing =
                _currentStageTarget;

            int actualHeal = Mathf.Min(
                healAmount,
                remainingStageHealing
            );

            bool healed = _health.Heal(actualHeal);

            if (healed)
            {
                _currentStageTarget -= actualHeal;
                _stageHealAccumulator -= actualHeal;
            }
        }

        if (_currentStageTarget <= 0)
        {
            CompleteStage();
        }
    }

    private void CompleteStage()
    {
        _currentStage++;

        _stageTimer = 0f;
        _stageHealAccumulator = 0f;

        if (_currentStage >= _stageHealingAmounts.Length ||
            _health.CurrentHealth >= _regenerationLimit)
        {
            StopRegeneration();
            return;
        }

        _currentStageTarget =
            _stageHealingAmounts[_currentStage];

        StartCoroutine(StagePauseRoutine());
    }

    private System.Collections.IEnumerator StagePauseRoutine()
    {
        _isRegenerating = false;

        yield return new WaitForSeconds(_stagePause);

        if (_health.CurrentHealth <= 0)
            yield break;

        if (_health.CurrentHealth >= _regenerationLimit)
            yield break;

        _isRegenerating = true;
    }

    private void StopRegeneration()
    {
        _isRegenerating = false;

        _stageTimer = 0f;
        _stageHealAccumulator = 0f;

        StopAllCoroutines();
    }
}
