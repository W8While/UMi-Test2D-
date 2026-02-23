using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "NewStand", menuName = "New Stand")]
    public class StandData : ScriptableObject
    {
        [SerializeField] private List<SkillData> _baseSkills;
        private List<SkillInstance> _allSkills = new List<SkillInstance>();
        public List<SkillInstance> AllSkills => _allSkills;

        public void SetSkills()
        {
            if (_baseSkills == null)
                return;
            foreach (SkillData skillData in _baseSkills)
                _allSkills.Add(skillData.GetSkillInstance());
        }

        public void UseSkill(int index, SkillContext skillContext)
        {
            if (index >= _allSkills.Count)
                return;
            _allSkills[index].OnUse(skillContext);
        }
    }
}
