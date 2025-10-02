using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Trigger : MonoBehaviour
{
    [SerializeField] private TMP_Text _valueText;

    private float _multiplier;
    private int _exactAmount;
    private bool _canTrigger = true;

    public void Initialize(float multiplier)
    {
        _multiplier = multiplier >= 1 ? multiplier : 1f / Mathf.RoundToInt(1 / multiplier);

        SetValueText();
    }

    public void Initialize(int amount)
    {
        _exactAmount = amount;

        SetValueText();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (_canTrigger && other.gameObject.TryGetComponent(out Player player))
        {
            _canTrigger = false;
            StartCoroutine(ResetTrigger());

            if (_multiplier != 0)
                player.MultiplyUnits(_multiplier);
            else
                player.AddUnits(_exactAmount);
        }
    }

    private IEnumerator ResetTrigger()
    {
        yield return new WaitForFixedUpdate();
        _canTrigger = true;
    }

    private void SetValueText()
    {
        string valueString;
        
        if (_multiplier != 0)
            valueString = _multiplier > 1 ? "x" + Mathf.RoundToInt(_multiplier) : "/" + Mathf.RoundToInt(1 / _multiplier);
        else
            valueString = _exactAmount > 0 ? "+" + _exactAmount : _exactAmount.ToString();

        _valueText.text = valueString;
    }
}
