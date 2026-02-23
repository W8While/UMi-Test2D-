
namespace Skill
{
    public abstract class SkillInstance
    {
        protected SkillData skillData;
        public SkillData SkillData => skillData;
        public SkillInstance(SkillData skillData) { this.skillData = skillData; }

        public abstract void OnAdded(SkillContext contex);
        public abstract void OnUse(SkillContext contex);
    }
}
