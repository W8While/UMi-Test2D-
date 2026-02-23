using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "RoundhouseKickData", menuName = "Skill/RoundhouseKickData")]
    public class RoundhouseKickData : SkillData
    {
        [SerializeField] private float _damage;
        public float Damage => _damage;
        [SerializeField] private float _radius;
        public float Radius => _radius;

        public override SkillInstance GetSkillInstance()
        {
            return new RoundhouseKickInstance(this);
        }
    }
}
