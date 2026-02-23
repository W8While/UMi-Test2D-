using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "EmperorPenguinData", menuName = "Skill/EmperorPenguinData")]
    public class EmperorPenguinData : SkillData
    {
        [SerializeField] private GameObject _emperorPenguinObject;
        public GameObject EmperorPenguinObject => _emperorPenguinObject;
        [SerializeField] private float _speed;
        public float Speed => _speed;
        [SerializeField] private float _distance;
        public float Distance => _distance;
        [SerializeField] private float _damage;
        public float Damage => _damage;
        [SerializeField] private float _radius;
        public float Radius => _radius;

        public override SkillInstance GetSkillInstance()
        {
            return new EmperorPenguinInstante(this);
        }
    }
}
