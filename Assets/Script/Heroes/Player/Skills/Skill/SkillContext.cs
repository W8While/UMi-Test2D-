
namespace Skill
{
    public class SkillContext
    {
        public SkillContext(ICasterState casterState, IWorldState worldState, ISkillRunner skillRunner)
        {
            this.CasterState = casterState;
            this.WorldState = worldState;
            this.SkillRunner = skillRunner;
        }

        public ICasterState CasterState { get ; private set; }
        public IWorldState WorldState { get; private set; }
        public ISkillRunner SkillRunner { get; private set; }
    }
}
