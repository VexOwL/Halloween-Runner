using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class PoolMono<T> where T : MonoBehaviour
{
    public T[] Prefabs { get; }
    public bool AutoExpand { get; set; }
    public Transform _container { get; }
    private List<T> _pool;

    public PoolMono(T[] prefabs, int size)
    {
        Prefabs = prefabs;
        _container = null;

        CreatePool(size);
    }

    public PoolMono(T[] prefabs, int size, Transform container)
    {
        Prefabs = prefabs;
        _container = container;

        CreatePool(size);
    }

    private void CreatePool(int size)
    {
        _pool = new List<T>();

        for (int i = 0; i < size; i++)
        {
            for (int index = 0; index < Prefabs.Length; index++)
            {
                CreateObject(index);

                if (_pool.Count >= size)
                {
                    return;
                }
            }
        }
    }

    private T CreateObject(int objectIndex = 0, bool isActiveByDefault = false)
    {
        var createdObject = Object.Instantiate(Prefabs[objectIndex], _container);

        createdObject.gameObject.SetActive(isActiveByDefault);
        _pool.Add(createdObject);
        return createdObject;
    }

    public bool HasFreeElement(out T element)
    {
        List<T> freeElements = new List<T>();
        
        foreach (var mono in _pool)
        {
            if (!mono.gameObject.activeInHierarchy)
            {
                freeElements.Add(mono);
            }
        }

        if(freeElements.Count > 0)
        {
            int i = Random.Range(0, freeElements.Count);

            element = freeElements[i];
            return true;
        }

        element = null;
        return false;
    }

    public T GetFreeElement()
    {
        if (HasFreeElement(out var element))
        {
            return element;
        }

        if (AutoExpand)
        {
            for (int index = 0; index < Prefabs.Length; index++)
            {
                CreateObject(index);
            }

            if (HasFreeElement(out var newElement))
            {
                return newElement;
            }
        }

        throw new Exception($"No free elements in pool of type {typeof(T)}");
    }
}