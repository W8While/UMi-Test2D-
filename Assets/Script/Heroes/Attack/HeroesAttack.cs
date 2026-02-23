using System;
using UnityEngine;

namespace Heroes
{
    public class HeroesAttack : MonoBehaviour
    {
        protected bool _isAttackReady;
        public event Action AttackEvent;

        private void Start()
        {
            _isAttackReady = true;
        }

        protected virtual void TryAttack()
        {
            if (_isAttackReady)
                Attack();
        }

        protected virtual void Attack()
        {
            _isAttackReady = false;
            AttackEvent?.Invoke();
        }
    }
}
