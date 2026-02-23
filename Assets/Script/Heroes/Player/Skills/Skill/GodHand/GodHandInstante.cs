using Heroes;
using UnityEngine;

namespace Skill
{
    public class GodHandInstante : SkillInstance
    {
        public GodHandInstante(GodHandData godHandData) : base(godHandData) { }
        private GodHandData _godHandData => (GodHandData)skillData;

        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            float angleZ = Mathf.Atan2(contex.CasterState.CasterDirection.y, contex.CasterState.CasterDirection.x) * Mathf.Rad2Deg;
            float angleY = 0;
            if (angleZ > 90 || angleZ < -90)
                angleY = 180;
            angleZ = angleZ == 180 ? 0 : angleZ;
            while (Mathf.Abs(angleZ) > 90)
                angleZ -= Mathf.Sign(angleZ) * 90;
            GameObject shield = Object.Instantiate(_godHandData.Shield, contex.CasterState.CasterPosition + contex.CasterState.CasterDirection * _godHandData.ShieldPosition,
                Quaternion.Euler(0, angleY, angleZ));
            shield.GetComponent<GodHandShield>().Init(contex.CasterState.CasterTransform, _godHandData.ShieldDuraction);
        }
    }
}
