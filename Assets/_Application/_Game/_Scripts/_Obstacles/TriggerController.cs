using UnityEngine;

public class TriggerController : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private Vector2 _badMP = new Vector2(0.2f, 0.51f);
    [SerializeField] private Vector2 _goodMP = new Vector2(2f, 51f);
    [SerializeField] private Vector2 _badVal = new Vector2(-20, -5.1f);
    [SerializeField] private Vector2 _goodVal = new Vector2(5, 21);

    [Header("Triggers")]
    [SerializeField] private Trigger[] _triggers;

    public enum Type { Positive, Negative }
    private Type _type;

    private float _multiplier;
    private int _amount;

    private Vector2 _defaultGood;
    private Vector2 _defaultBad;

    private void Awake()
    {
        _defaultGood = _goodVal;
        _defaultBad = _badVal;
    }

    public void Initialize(int playerUnits)
    {
        _badVal = new Vector2(-playerUnits * 0.2f, -playerUnits * 1.1f);
        _goodVal = new Vector2(playerUnits * 0.2f, playerUnits * 2f);

        if (_goodVal.x < 1) _goodVal = _defaultGood;
        if (_badVal.x > -1) _badVal = _defaultBad;

        SetValues();
    }

    public void Initialize(int playerUnits, Type type)
    {
        _badVal = new Vector2(-playerUnits * 0.2f, -playerUnits * 1.1f);
        _goodVal = new Vector2(playerUnits * 0.2f, playerUnits * 2f);

        if (_goodVal.x < 1) _goodVal = _defaultGood;
        if (_badVal.x > -1) _badVal = _defaultBad;

        SetValues(type);
    }

    private void SetValues()
    {
        _type = Random.Range(0, 2) == 0 ? Type.Positive : Type.Negative;

        _multiplier = _type == Type.Positive ? Random.Range(_goodMP.x, _goodMP.y) : Random.Range(_badMP.x, _badMP.y);
        _amount = _type == Type.Positive ? (int)Random.Range(_goodVal.x, _goodVal.y) : (int)Random.Range(_badVal.x, _badVal.y);

        Shuffle(_triggers);

        for (int i = 0; i < _triggers.Length; i++)
        {
            if (i % 2 != 0)
                _triggers[i].Initialize(_multiplier);
            else
                _triggers[i].Initialize(_amount);
        }
    }

    private void SetValues(Type type)
    {
        _multiplier = type == Type.Positive ? Random.Range(_goodMP.x, _goodMP.y) : Random.Range(_badMP.x, _badMP.y);
        _amount = type == Type.Positive ? (int)Random.Range(_goodVal.x, _goodVal.y) : (int)Random.Range(_badVal.x, _badVal.y);

        Shuffle(_triggers);

        for (int i = 0; i < _triggers.Length; i++)
        {
            if (i % 2 != 0)
                _triggers[i].Initialize(_multiplier);
            else
                _triggers[i].Initialize(_amount);
        }
    }

    private void Shuffle(Trigger[] array)
    {
        var count = array.Length;
        var last = count - 1;

        for (var i = 0; i < last; ++i)
        {
            var randomIndex = Random.Range(i, count);
            var temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }
}