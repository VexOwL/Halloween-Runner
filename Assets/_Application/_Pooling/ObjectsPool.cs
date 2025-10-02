using System.Collections.Generic;
using UnityEngine;

public class ObjectsPool : MonoBehaviour
{
    [SerializeField] private int _size = 10;
    [SerializeField] private bool _autoExpand = true;
    [SerializeField] private MonoBehaviour[] _prefabs;
    private PoolMono<MonoBehaviour> _poolMono;

    private void Awake()
    {
        List<MonoBehaviour> poolables = new List<MonoBehaviour>();

        foreach (var prefab in _prefabs)
        {
            if (prefab is IPoolable)
            {
                poolables.Add(prefab);
            }
            else
                Debug.LogError($"{prefab.name} does not implement IPoolable. Object wont be used.");
        }

        MonoBehaviour[] poolPrefabs = poolables.ToArray();

        _poolMono = new PoolMono<MonoBehaviour>(poolPrefabs, _size, transform);
        _poolMono.AutoExpand = _autoExpand;
    }

    public IPoolable CreateObject(Vector3 position, Transform parent = null)
    {
        var obj = _poolMono.GetFreeElement();
        obj.gameObject.SetActive(true);
        obj.transform.position = position;
        obj.transform.parent = parent;

        return obj as IPoolable;
    }
}