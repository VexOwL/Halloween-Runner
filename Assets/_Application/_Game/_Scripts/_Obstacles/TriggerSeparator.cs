using UnityEngine;

public class TriggerSeparator : MonoBehaviour
{
    [SerializeField] private float _pushForce = 5f;
    [SerializeField] private Position _position;

    private enum Position { Left, Middle, Right };

    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Player player))
        {
            Vector3 direction = (player.transform.position.x > transform.position.x) ? Vector3.left : Vector3.right;

            if (_position == Position.Left)
                direction = Vector3.right;
            else if (_position == Position.Right)
                direction = Vector3.left;

            player.transform.position += direction * _pushForce * Time.fixedDeltaTime;
        }
    }
}
