using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    public class LightningAccelInstance : SkillInstance
    {
        public LightningAccelInstance(LightningAccelData lightningAccelData) : base(lightningAccelData) { }
        private LightningAccelData _lightningAccelData => (LightningAccelData)skillData;

        private SkillContext _contex;
        private Vector3 _endPosition;

        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            List<AttackBallInstance> allAttackBalls = contex.WorldState.GetComponentInVision<AttackBallInstance>(_lightningAccelData.Distance, 360);
            foreach (AttackBallInstance attackBallInstance in allAttackBalls)
                attackBallInstance.BlockAttackBall();
            _contex = contex;
            _contex.CasterState.DisableMove();
            _endPosition = _contex.CasterState.CasterPosition + _contex.CasterState.CasterDirection * _lightningAccelData.Distance;
            _contex.SkillRunner.WaitTime(Time.deltaTime, Dash);            
        }

        private void Dash()
        {
            if ((_endPosition - _contex.CasterState.CasterTransform.position).magnitude <= 0.05f)
            {
                EndDash();
                return;
            }
            _contex.CasterState.CasterTransform.position = Vector3.MoveTowards(_contex.CasterState.CasterTransform.position, _endPosition, _lightningAccelData.Speed * Time.deltaTime);
            _contex.SkillRunner.WaitTime(Time.deltaTime, Dash);
        }
        private void EndDash()
        {
            _contex.CasterState.EnableMove();
        }
    }
}
