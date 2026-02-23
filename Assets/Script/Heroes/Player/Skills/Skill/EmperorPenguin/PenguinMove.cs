using Heroes;
using UnityEngine;

namespace Skill
{
    public class PenguinMove : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private EmperorPenguinData _penguinData;

        private Vector2 _velocity;

        private Vector3 _startPos;
        [SerializeField] private bool _isLeft;
        [SerializeField] private bool _isRight;
        private bool _isChangeDirection;

        public void Init(EmperorPenguinData _emperorPenguinData)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _penguinData = _emperorPenguinData;
            _startPos = transform.position;
            _velocity = transform.up;
            if (_isLeft)
                _velocity = transform.up - (transform.right * 1f);
            if (_isRight)
                _velocity = transform.up + (transform.right * 1f);
        }

        private void FixedUpdate()
        {
            if (gameObject.activeSelf)
            {
                if ((transform.position - _startPos).magnitude >= _penguinData.Distance)
                {
                    DestroyObj();
                    return;
                }
                Move();
            }
        }

        private void DestroyObj()
        {
            gameObject.SetActive(false);
            Destroy(gameObject, 1f);
        }

        private void Move()
        {
            _rigidbody.linearVelocity = _velocity * _penguinData.Speed;
            if (_isChangeDirection)
                return;
            if (_isLeft)
                LeftMove();
            if(_isRight)
                RightMove();
        }

        private void LeftMove()
        {
            if ((transform.position - _startPos).magnitude >= _penguinData.Distance / 2)
            {
                _velocity = transform.up + (transform.right * 1f);
                _isChangeDirection = true;
            }
        }
        private void RightMove()
        {
            if ((transform.position - _startPos).magnitude >= _penguinData.Distance / 2)
            {
                _velocity = transform.up - (transform.right * 1f);
                _isChangeDirection = true;
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<HeroesSkillTrigger>(out HeroesSkillTrigger heroesSkillTrigger))
            {
                heroesSkillTrigger.GetDamage(10);
                DestroyObj();
            }
        }
    }
}
