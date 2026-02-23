using Heroes;
using System.Collections.Generic;

namespace Skill
{
    public class HeavensTimeInstante : SkillInstance
    {
        public HeavensTimeInstante (HeavensTimeData heavensTimeData) : base(heavensTimeData) { }


        private HeavensTimeData _heavensTimeData => (HeavensTimeData)skillData;

        private List<MoveTrigger> _moveTriggers;

        public override void OnAdded(SkillContext contex)
        {
        }

        public override void OnUse(SkillContext contex)
        {
            _moveTriggers = contex.WorldState.GetMoveTargetArea(_heavensTimeData.Radius);
            foreach (MoveTrigger moveTrigger in _moveTriggers)
                moveTrigger.OnDisableMove();
            contex.SkillRunner.WaitTime(_heavensTimeData.Time, EndingSkill);
        }

        private void EndingSkill()
        {
            foreach (MoveTrigger moveTrigger in _moveTriggers)
            {
                if  (moveTrigger.gameObject.activeSelf)
                    moveTrigger.OnEnableMove();
            }
        }
    }
}
