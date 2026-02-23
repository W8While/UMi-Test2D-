using Skill;
using UnityEngine;

namespace Slill
{
    [CreateAssetMenu(fileName = "KillerSlideData", menuName = "Skill/KillerSlideData")]
    public class KillerSlideData :SkillData
    {
        [SerializeField] private float _maxDistance;
        public float MaxDistance => _maxDistance;
        [SerializeField] private float _speed;
        public float Speed => _speed;

        public override SkillInstance GetSkillInstance()
        {
            return new KillerSlideInstance(this);
        }
    }
}
