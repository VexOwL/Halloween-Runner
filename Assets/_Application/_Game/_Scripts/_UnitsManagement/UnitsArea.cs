using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Spawner))]
public abstract class UnitsArea : MonoBehaviour
{
    [Header("Units Spawn")]
    [SerializeField] protected int _startCount = 1;
    [SerializeField] protected TMP_Text _unitsCountText;
    [SerializeField] protected ParticleSystem _deathParticles;

    public int UnitsCount { get; private set; }
    protected Spawner _spawner;
    protected Animator _unitsCountAnimator;
    protected Coroutine _unitsCountAnimatorCoroutine;

    public void Initialize(int startCount)
    {
        if (startCount <= 0) return;

        _startCount = startCount;
    }

    public void MultiplyUnits(float multiplier)
    {
        int targetAmount = Mathf.RoundToInt(multiplier * UnitsCount) - UnitsCount;

        AddCountAmount(targetAmount);

        _spawner.SpawnToTarget(UnitsCount);

        if (multiplier > 1 && gameObject.activeSelf)
            PlayCountAnimation(Data.AnimationParameter.Add, "+");
        else if (gameObject.activeSelf)
            PlayCountAnimation(Data.AnimationParameter.Subtract, "-");
    }

    public void AddUnits(int amount)
    {
        AddCountAmount(amount);

        _spawner.SpawnToTarget(UnitsCount);

        if (amount > 0 && gameObject.activeSelf)
            StartCoroutine(CountAnimationCoroutine(Data.AnimationParameter.Add, "+"));
        else if (gameObject.activeSelf)
            StartCoroutine(CountAnimationCoroutine(Data.AnimationParameter.Subtract, "-"));
    }

    protected void AddCountAmount(int amount)
    {
        UnitsCount += amount;

        _unitsCountText.text = UnitsCount > 0 ? UnitsCount.ToString() : "0";

        if (UnitsCount <= 0)
                Die();
    }

    protected virtual void Die()
    {
        gameObject.SetActive(false);
        Instantiate(_deathParticles, transform.position, _deathParticles.transform.rotation);
    }

    protected void PlayCountAnimation(string trigger, string operationSymbol)
    {
        if (_unitsCountAnimatorCoroutine == null)
            _unitsCountAnimatorCoroutine = StartCoroutine(CountAnimationCoroutine(trigger, operationSymbol));
        else
        {
            StopCoroutine(_unitsCountAnimatorCoroutine);
            _unitsCountAnimatorCoroutine = null;
            // PlayAnimation(trigger, operationSymbol);
        }
    }

    protected IEnumerator CountAnimationCoroutine(string trigger, string operationSymbol)
    {
        _unitsCountAnimator.SetTrigger(trigger);

        _unitsCountText.text = operationSymbol + _unitsCountText.text;

        yield return new WaitForSeconds(0.4f);

        _unitsCountText.text = UnitsCount > 0 ? UnitsCount.ToString() : "0";
    }
}