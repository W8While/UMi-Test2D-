using Heroes;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    public class ThunderBeastInstance : SkillInstance
    {
        public ThunderBeastInstance(ThunderBeastData thunderBeastData) : base(thunderBeastData){}
        private ThunderBeastData _thunderBeastData => (ThunderBeastData)skillData;

        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            List<ThunderBeastTrigger> triggers = contex.WorldState.GetComponentInVision<ThunderBeastTrigger>(_thunderBeastData.Distance, 20);
            float angleZ = Mathf.Atan2(contex.CasterState.CasterDirection.y, contex.CasterState.CasterDirection.x) * Mathf.Rad2Deg;

            GameObject obj = Object.Instantiate(_thunderBeastData.DefaultCast, contex.CasterState.CasterPosition, Quaternion.Euler(0, 0, angleZ));
            Object.Destroy(obj, 3f);
            if (triggers.Count > 0)
            {
                GameObject obj2 = Object.Instantiate(_thunderBeastData.TriggerCast, triggers[0].transform.position, Quaternion.identity);
                Object.Destroy(obj2, 3f);
                return;
            }
        }
    }
}
