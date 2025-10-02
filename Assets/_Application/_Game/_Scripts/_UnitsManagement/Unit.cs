using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Unit : MonoBehaviour, IPoolable
{
    [SerializeField] protected ParticleSystem _particles;
    public Action Disabled;
    public Action CollidedEnemyUnit;

    public void DamageArea()
    {
        CollidedEnemyUnit?.Invoke();

        _particles.Play();
    }

    public void Disable()
    {
        gameObject.SetActive(false);

        Disabled?.Invoke();

        Disabled = null;
    }

    public void Initialize(){}
}
