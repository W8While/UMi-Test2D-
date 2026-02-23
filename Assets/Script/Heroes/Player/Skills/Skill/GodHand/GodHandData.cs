using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "GodHandData", menuName = "Skill/GodHandData")]
    public class GodHandData : SkillData
    {
        [SerializeField] private float _shieldDuraction;
        public float ShieldDuraction => _shieldDuraction;
        [SerializeField] private GameObject _shield;
        public GameObject Shield => _shield;
        [SerializeField] private float _shieldPosition;
        public float ShieldPosition => _shieldPosition;

        public override SkillInstance GetSkillInstance()
        {
            return new GodHandInstante(this);
        }
    }
}
