using UnityEngine;

public class RecordPlayer : MonoBehaviour
{
    [SerializeField] private Transform _player;

    private float _offsetZ = -2.5f;

    private void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, _player.position.z + _offsetZ);
    }
}