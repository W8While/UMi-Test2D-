using Unity.VisualScripting;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _player;
    [SerializeField] private Vector2 _squareSize;

    private void LateUpdate()
    {
        if (!_player.gameObject.activeSelf || _player.gameObject.IsDestroyed())
        {
            return;
        }
        Vector3 camPos = transform.position;
        Vector3 _targetPosition = new Vector3(_player.position.x, _player.position.y, transform.position.z);
        Vector2 distance = _targetPosition - camPos;

        if (Mathf.Abs(distance.x) > _squareSize.x)
        {
            camPos.x = _targetPosition.x - Mathf.Sign(distance.x) * _squareSize.x;
        }
        if (Mathf.Abs(distance.y) > _squareSize.y)
        {
            camPos.y = _targetPosition.y - Mathf.Sign(distance.y) * _squareSize.y;
        }
        transform.position = camPos;

    }
}

