using System;
using UnityEngine;

namespace Heroes
{
    public class BaseStats : MonoBehaviour
    {
        [SerializeField] private HeroesData _heroesData;
        public HeroesData HeroesData => _heroesData;

        private int _maxHealtPoint;
        private int _currentHealthPoint;

        public event Action<BaseStats> Dead;
        public event Action<int, int> HpChange;

        private void Start()
        {
            _maxHealtPoint = _currentHealthPoint = _heroesData.BaseHealtPoint;
        }

        public void GetDamage(int damage)
        {
            damage = Mathf.Clamp(damage, 0, _currentHealthPoint);
            _currentHealthPoint -= damage;
            HpChange?.Invoke(_currentHealthPoint, _maxHealtPoint);
            //Debug.Log($"{_heroesData.Name} получил {damage} урона, осталось {_currentHealthPoint} хп!");
            if (_currentHealthPoint <= 0)
            {
                //Debug.Log($"{_heroesData.Name} умер!");
                Dead?.Invoke(this);
                return;
            }
        }

        public int Attack()
        {
            return _heroesData.BaseDamage;
        }
    }
}
