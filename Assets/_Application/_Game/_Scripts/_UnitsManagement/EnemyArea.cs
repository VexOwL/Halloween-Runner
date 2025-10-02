using UnityEngine;

public class EnemyArea : UnitsArea
{
    [Header("Enemy Parameters")]
    [SerializeField] private Vector2 _startCountRange = new Vector2(1, 15);
    [SerializeField] private float _speed = 2;
    [SerializeField] private float _slowdownMultiplier = 0.1f;

    private float _playerOriginalSpeed = 1f;
    private Vector3 _moveVector = Vector3.zero;
    private Player _targetPlayer = null;

    private void OnEnable()
    {
        _startCount = Random.Range((int)_startCountRange.x, (int)_startCountRange.y + 1);
    }

    private void Awake()
    {
        _spawner = GetComponent<Spawner>();
        _unitsCountAnimator = _unitsCountText.gameObject.GetComponent<Animator>();
    }

    private void Start()
    {
        _spawner.Spawn(_startCount);

        AddCountAmount(_startCount);

        // if (_spawner.PoolObjects.Count > 0)
        //     _spawner.AreaDamaged += () => AddUnits(_startCount / _spawner.PoolObjects.Count * -1);
        // else
        _spawner.AreaDamaged += () =>
        {
            AddUnits(-1);

            _spawner.Reposition();
        };
    }

    private void FixedUpdate()
    {
        if (_moveVector != Vector3.zero)
            transform.position += _speed * _moveVector * Time.fixedDeltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player player))
        {
            _targetPlayer = player;

            player.SpeedMultiplier = _slowdownMultiplier;

            _moveVector = player.transform.position - transform.position;
        }
    }

    // private void OnTriggerStay(Collider other)
    // {
    //     if (other.gameObject.TryGetComponent(out Player player))
    //     {
    //         _targetPlayer = player;

    //         player.SpeedMultiplier = _slowdownMultiplier;

    //         _moveVector = player.transform.position - transform.position;
    //     }
    // }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player player))
        {
            player.SpeedMultiplier = _playerOriginalSpeed;

            _moveVector = Vector3.zero;

            Die();
        }
    }

    protected override void Die()
    {
        if (_targetPlayer != null)
            _targetPlayer.SpeedMultiplier = _playerOriginalSpeed;

        _spawner.AreaDamaged -= () => AddUnits(-1);
        _spawner.AreaDamaged -= () => AddUnits(_startCount / _spawner.PoolObjects.Count * -1);

        base.Die();

        Destroy(gameObject);
    }
}