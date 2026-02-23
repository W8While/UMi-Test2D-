using UnityEngine;

namespace Skill
{
    public abstract class SkillData : ScriptableObject
    {
        [SerializeField] private string _name;
        public string Name => _name;
        [SerializeField] private string _description;
        public string Description => _description;
        [SerializeField] private Sprite _sprite;
        public Sprite Sprite => _sprite;
        [SerializeField] private float _baseCooldawn;
        public float BaseCooldawn => _baseCooldawn;

        public abstract SkillInstance GetSkillInstance();
    }
}
