using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "ShippuuDashData", menuName = "Skill/ShippuuDashData")]
    public class ShippuuDashData : SkillData
    {
        [SerializeField] private float _speed;
        public float Speed => _speed;
        [SerializeField] private float _distance;
        public float Distance => _distance;

        public override SkillInstance GetSkillInstance()
        {
            return new ShippuuDashInstante(this);
        }
    }
}
