using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "HeavensTimeData", menuName = "Skill/HeavensTimeData")]
    public class HeavensTimeData : SkillData
    {
        [SerializeField] private float _radius;
        public float Radius => _radius;
        [SerializeField] private float _time;
        public float Time => _time;

        public override SkillInstance GetSkillInstance()
        {
            return new HeavensTimeInstante(this);
        }
    }
}
