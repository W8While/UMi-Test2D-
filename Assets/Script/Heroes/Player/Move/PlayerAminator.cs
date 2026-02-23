using UnityEngine;
using UnityEngine.Rendering;

namespace Player
{
    public class PlayerAminator : MonoBehaviour
    {
        private PlayerMove _playerMove;
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _spriteTransform;
        private void Awake()
        {
            _playerMove = GetComponent<PlayerMove>();
        }
        private void OnEnable()
        {
            _playerMove.isRun += IsRun;
            _playerMove.Rotate += Rotate;
        }

        private void IsRun(bool isRun)
        {
            if (isRun)
                _animator.SetBool("isRun", true);
            else
                _animator.SetBool("isRun", false);
        }

        private void Rotate(Vector2 directional)
        {
            if (directional.x > 0)
                _spriteTransform.rotation = Quaternion.Euler(0, 0, 0);
            if (directional.x < 0)
                _spriteTransform.rotation = Quaternion.Euler(0, 180, 0);
        }

        private void OnDisable()
        {
            _playerMove.isRun -= IsRun;
            _playerMove.Rotate -= Rotate;
        }
    }
}
