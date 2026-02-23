using UnityEngine;

namespace Heroes
{
    [CreateAssetMenu(fileName = "NewHeroes", menuName = "Heroes/NewHeroes")]
    public class HeroesData : ScriptableObject
    {
        [SerializeField] private string _name;
        public string Name => _name;
        [SerializeField] private int _baseHealtPoint;
        public int BaseHealtPoint => _baseHealtPoint;
        [SerializeField] private float _baseMoveSpeed;
        public float BaseMoveSpeed => _baseMoveSpeed;
        [SerializeField] private int _baseDamage;
        public int BaseDamage => _baseDamage;
        [SerializeField] private float _baseVisionRange;
        public float BaseVisionRange => _baseVisionRange;
        [SerializeField] private float _baseAttackRange;
        public float BaseAttackRange => _baseAttackRange;
        [SerializeField] private float _baseAttackSpeed;
        public float BaseAttackSpeed => _baseAttackSpeed;
    }
}
