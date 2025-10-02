using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Linq;
using System;

[RequireComponent(typeof(ObjectsPool))]
public class Spawner : MonoBehaviour
{
    [SerializeField] private int _maxAmount = 10;
    private float _radiusIncrement = 1f;

    public List<IPoolable> PoolObjects { get; private set; } = new List<IPoolable>();
    public Action AreaDamaged;
    private ObjectsPool _pool;

    private void Awake()
    {
        _pool = GetComponent<ObjectsPool>();

        _radiusIncrement = transform.localScale.x * 0.16f;
    }

    public void Spawn(int amount)
    {
        int room = _maxAmount - PoolObjects.Count;
        int spawnAmount = amount > room ? room : amount;

        if (spawnAmount <= 0) return;

        for (int i = 0; i < spawnAmount; i++)
        {
            var pos = transform.position + GetPosition(PoolObjects.Count + i);
            var spawnedObject = _pool.CreateObject(pos, transform) as Unit;
            spawnedObject.Initialize();

            spawnedObject.CollidedEnemyUnit += () => AreaDamaged?.Invoke();
            spawnedObject.Disabled += () =>
            {
                spawnedObject.CollidedEnemyUnit += () => AreaDamaged?.Invoke();
                PoolObjects.Remove(spawnedObject);
            };

            if (!PoolObjects.Contains(spawnedObject))
                PoolObjects.Add(spawnedObject);
        }
    }

    public void SpawnToTarget(int targetAmount)
    {
        if (targetAmount <= 0)
            Despawn(PoolObjects.Count);
        else if (targetAmount < PoolObjects.Count)
        {
            Despawn(PoolObjects.Count - targetAmount);
            Reposition();
        }
        else if (targetAmount > PoolObjects.Count)
            Spawn(targetAmount - PoolObjects.Count);
        else
            return;
    }

    private void Despawn(int amount)
    {
        PoolObjects.Take(amount).ToList().ForEach(obj => obj.Disable());
    }

    private Vector3 GetPosition(int index)
    {
        if (index == 0) return Vector3.zero;

        int total = 0;
        int k = 0;
        while (total + (k == 0 ? 1 : 6 * k) <= index)
        {
            total += k == 0 ? 1 : 6 * k;
            k++;
        }

        int objectsInThisRing = k == 0 ? 1 : 6 * k;
        int positionInRing = index - total;

        if (k == 0) return Vector3.zero;

        float angle = positionInRing * (360f / objectsInThisRing);
        float radius = _radiusIncrement * k;
        Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.forward;
        return direction * radius;
    }

    public void Reposition()
    {
        for (int i = 0; i < PoolObjects.Count; i++)
        {
            (PoolObjects[i] as Unit).transform.position = transform.position + GetPosition(i);
        }
    }
}
