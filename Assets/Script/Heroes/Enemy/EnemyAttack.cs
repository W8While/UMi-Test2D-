using System;
using Heroes;
using UnityEngine;
using Player;

namespace Enemy
{
    public class EnemyAttack : HeroesAttack
    {
        [SerializeField] private GameObject _attackBall;
        private BaseStats _baseStats;
        private Transform _targetPosition;
        private Rigidbody2D _rb;

        private bool _isFollowTarget;

        private MoveTrigger _moveTrigger;

        private void Awake()
        {
            _baseStats = GetComponent<BaseStats>();
            _rb = GetComponent<Rigidbody2D>();
            _isFollowTarget = false;
            _moveTrigger = GetComponent<MoveTrigger>();
        }

        private void MoveToTarget()
        {

            Vector2 directional = new Vector2(_targetPosition.position.x, _targetPosition.position.y) - _rb.position;
            directional.Normalize();
            _rb.linearVelocity = directional * _baseStats.HeroesData.BaseMoveSpeed;
        }

        private void FixedUpdate()
        {
            if (!_moveTrigger.EnableMove)
            {
                _isFollowTarget = false;
                _targetPosition = null;
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, _baseStats.HeroesData.BaseVisionRange);

            foreach (Collider2D col in cols)
            {
                if (col.GetComponent<PlayerTrigger>() && col.gameObject.activeSelf)
                {
                    _targetPosition = col.transform;
                    if (Vector2.Distance(_targetPosition.position, _rb.position) <= _baseStats.HeroesData.BaseAttackRange)
                    {
                        TryAttack();
                        _rb.linearVelocity = Vector2.zero;
                        return;
                    }
                    _isFollowTarget = true;
                    MoveToTarget();
                    return;
                }
            }

            _isFollowTarget = false;
            _targetPosition = null;
            _rb.linearVelocity = Vector2.zero;
        }


        protected override void Attack()
        {
            base.Attack();
            Invoke(nameof(AttackRefresh), _baseStats.HeroesData.BaseAttackSpeed);
            
            if (_targetPosition.TryGetComponent<BaseStats>(out BaseStats targetState))
            {
                GameObject attackBall = Instantiate(_attackBall, transform.position, Quaternion.identity);
                attackBall.GetComponent<AttackBallInstance>().Init(targetState, _baseStats.HeroesData.BaseDamage);
            }
        }

        private void AttackRefresh()
        {
            _isAttackReady = true;
        }
    }
}
