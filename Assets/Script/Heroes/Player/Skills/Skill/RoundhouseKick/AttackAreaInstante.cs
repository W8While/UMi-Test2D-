using Enemy;
using System.Collections.Generic;
using UnityEngine;
using Heroes;

namespace Skill
{
    public class RoundhouseKickInstance : SkillInstance
    {
        public RoundhouseKickInstance(RoundhouseKickData roundhouseKickData) : base(roundhouseKickData) {}

        private RoundhouseKickData _roundhouseKickData => (RoundhouseKickData)skillData;

        public override void OnAdded(SkillContext contex)
        {
            Debug.Log("Addition");
        }

        public override void OnUse(SkillContext contex)
        {
            List<HeroesSkillTrigger> targetSkillTriggers = contex.WorldState.GetEnemyArea(_roundhouseKickData.Radius);
            foreach (HeroesSkillTrigger targetSkillTrigger in targetSkillTriggers)
                targetSkillTrigger.GetDamage(_roundhouseKickData.Damage);
        }
    }
}
