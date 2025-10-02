using UnityEngine;

public class EnemyUnit : Unit, IPoolable
{
    private Rigidbody _rigidbody;
    private Spawner _spawner;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerUnit player))
        {
            player.DamageArea();

            DamageArea();
        }
    }
}