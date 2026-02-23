using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "ThunderBeastData", menuName = "Skill/ThunderBeastData")]
    public class ThunderBeastData : SkillData
    {
        [SerializeField] private float _distance;
        public float Distance => _distance;
        [SerializeField] private float _damage;
        public float Damage => _damage;
        [SerializeField] private GameObject _defaultCast;
        public GameObject DefaultCast => _defaultCast;
        [SerializeField] private GameObject _triggerCast;
        public GameObject TriggerCast => _triggerCast;

        public override SkillInstance GetSkillInstance()
        {
            return new ThunderBeastInstance(this);
        }
    }
}
