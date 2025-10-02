using System;
using UnityEngine;

[RequireComponent(typeof(Spawner))]
public class Player : UnitsArea
{
    [Header("Movement")]
    [SerializeField] private float _speed;
    [SerializeField] private float _strafeSpeed;
    [SerializeField] private Vector2 _constraints = new Vector2(-1.7f, 1.6f);

    private float _moveVector;
    private InputSystem _input;
    [NonSerialized] public float SpeedMultiplier = 1f;
    public Action Dead;

    private void Awake()
    {
        _input = new InputSystem();
        _input.Player.Enable();

        _spawner = GetComponent<Spawner>();
        _unitsCountAnimator = _unitsCountText.gameObject.GetComponent<Animator>();

        _spawner.AreaDamaged += () =>
        {
            AddUnits(-1);

            _spawner.Reposition();
        };
    }

    private void Start()
    {
        _spawner.Spawn(_startCount);

        AddCountAmount(_startCount);
    }

    private void Update()
    {
        ReadMoveVector();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void ReadMoveVector()
    {
        _moveVector = _input.Player.Move.ReadValue<float>();
    }

    private void Move()
    {
        transform.position += Vector3.forward * _speed * SpeedMultiplier * Time.fixedDeltaTime;

        if (_moveVector != 0)
            transform.position += Vector3.right * _moveVector * _strafeSpeed * Time.fixedDeltaTime;

        if (transform.position.x <= _constraints.x)
        {
            transform.position += Vector3.right * (_moveVector * -1) * _strafeSpeed * Time.fixedDeltaTime;
        }
        else if (transform.position.x >= _constraints.y)
        {
            transform.position += Vector3.right * (_moveVector * -1) * _strafeSpeed * Time.fixedDeltaTime;
        }
    }

    protected override void Die()
    {
        base.Die();

        _input.Player.Disable();
        
        Dead?.Invoke();
    }
}
