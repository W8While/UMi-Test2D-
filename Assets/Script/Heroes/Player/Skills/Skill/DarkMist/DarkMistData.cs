using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "DarkMistData", menuName = "Skill/DarkMistData")]
    public class DarkMistData : SkillData
    {
        [SerializeField] private GameObject _darkMistObject;
        public GameObject DarkMistObject => _darkMistObject;
        [SerializeField] private float _radius;
        public float Radius => _radius;
        [SerializeField] private float _duraction;
        public float Duraction => _duraction;

        public override SkillInstance GetSkillInstance()
        {
            return new DarkMistinstance(this);
        }
    }
}
