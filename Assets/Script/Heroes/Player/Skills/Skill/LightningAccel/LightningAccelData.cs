using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "LightningAccelData", menuName = "Skill/LightningAccelData")]
    public class LightningAccelData : SkillData
    {
        [SerializeField] private float _distance;
        public float Distance => _distance;
        [SerializeField] private float _speed;
        public float Speed => _speed;

        public override SkillInstance GetSkillInstance()
        {
            return new LightningAccelInstance(this);
        }
    }
}
