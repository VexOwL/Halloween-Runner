using System;
using UnityEngine;

public class LevelAsset : MonoBehaviour
{
    public Action CheckpointReached;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player player))
        {
            CheckpointReached?.Invoke();
        }
    }
}