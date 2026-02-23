using Heroes;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    public class FireTornadoBall : MonoBehaviour
    {
        private Vector3 _endPosition;
        private float _damage;
        private float _speed;
        private float _damageRadius;
        public void Init(Vector3 endPosition, float damage, float ballSpeed, float damageRadius)
        {
            _endPosition = endPosition;
            _damage = damage;
            _speed = ballSpeed;
            _damageRadius = damageRadius;
        }


        private void Update()
        {
            if (!gameObject.activeSelf)
                return;
            if ((_endPosition - transform.position).magnitude <= 0.05f)
                Attack();
            Move();
        }
        private void Attack()
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, _damageRadius);

            List<HeroesSkillTrigger> enemyInAttackRange = new List<HeroesSkillTrigger>();
            foreach (Collider2D col in cols)
                if (col.GetComponent<HeroesSkillTrigger>() && col.gameObject.activeSelf)
                    enemyInAttackRange.Add(col.GetComponent<HeroesSkillTrigger>());

            foreach (HeroesSkillTrigger enemyStats in enemyInAttackRange)
                enemyStats.GetDamage(_damage);

            DestroyObj();
        }
        private void Move()
        {
            transform.position = Vector3.MoveTowards(transform.position, _endPosition, _speed * Time.deltaTime);
        }

        private void DestroyObj()
        {
            gameObject.SetActive(false);
            Destroy(gameObject, 1f);
        }
    }
}
