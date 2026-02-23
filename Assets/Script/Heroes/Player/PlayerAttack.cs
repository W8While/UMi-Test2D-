using System.Collections.Generic;
using UnityEngine;
using Heroes;

namespace Player
{
    public class PlayerAttack : HeroesAttack
    {
        [SerializeField] private GlobalInputController _globalInputController;
        private BaseStats _baseStats;

        private void Awake()
        {
            _baseStats = GetComponent<BaseStats>();
        }

        private void OnEnable()
        {
            _globalInputController.Attack += TryAttack;
        }


        protected override void Attack()
        {
            base.Attack();
            //Invoke(nameof(AttackRefresh), _baseStats.HeroesData.BaseAttackSpeed);
            //Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, _baseStats.HeroesData.BaseAttackRange);

            //List<BaseStats> enemyInAttackRange = new List<BaseStats>();
            //foreach (Collider2D col in cols)
            //    if (col.GetComponent<EnemyTrigger>() && col.gameObject.activeSelf)
            //        enemyInAttackRange.Add(col.GetComponent<BaseStats>());
            //if (enemyInAttackRange.Count == 0)
            //    return;

            //foreach (BaseStats enemyStats in enemyInAttackRange)
            //    enemyStats.GetDamage(_baseStats.HeroesData.BaseDamage);
        }

        private void AttackRefresh()
        {
            _isAttackReady = true;
        }

        private void OnDisable()
        {
            _globalInputController.Attack -= TryAttack;
        }
    }
}