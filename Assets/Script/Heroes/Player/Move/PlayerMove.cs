using System;
using UnityEngine;
using Heroes;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMove : MonoBehaviour
    {
        [SerializeField] private GlobalInputController _globalInputController;

        private Vector2 _rotate;
        public Vector2 CurrentRotate => _rotate;
        public Vector2 CurrentDirection;

        private bool _isRun;

        private BaseStats _baseStats;
        private Rigidbody2D _rb;
        private Vector2 _lastPosition;

        public Action<Vector2> Rotate;
        public Action<bool> isRun;

        private bool _canMove;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _baseStats = GetComponent<BaseStats>();
            _lastPosition = transform.position;
            _canMove = true;
        }

        private void OnEnable()
        {
            _globalInputController.Move += MoveEvent;
        }

        private void FixedUpdate()
        {
            if (!_canMove)
                return;
            Vector2 newVeclocity = _rotate * _baseStats.HeroesData.BaseMoveSpeed;
            _rb.linearVelocity = newVeclocity;
            _lastPosition = _rb.position;
        }

        private void LateUpdate()
        {
            if (!_canMove)
                return;
            if (Vector2.Distance(_rb.position, _lastPosition) < 0.01f && _isRun)
            {
                _isRun = false;
                isRun?.Invoke(_isRun);
            }
            if (Vector2.Distance(_rb.position, _lastPosition) > 0.01f && !_isRun)
            {
                _isRun = true;
                isRun?.Invoke(_isRun);
            }

        }

        private void MoveEvent(Vector2 rotation)
        {
            if (!_canMove)
                return;
            _rotate = rotation;
            if (rotation != Vector2.zero)
                CurrentDirection = rotation;
            Rotate?.Invoke(_rotate);
        }

        public void DisableMove()
        {
            _canMove = false;
            Stop();
        }
        public void EnableMove()
        {
            _canMove = true;
        }
        private void Stop()
        {
            _rb.linearVelocity = Vector2.zero;
            Rotate?.Invoke(Vector2.zero);
            isRun?.Invoke(false);

        }
        private void OnDisable()
        {
            _globalInputController.Move -= MoveEvent;
        }
    }
}
