using UnityEngine;

namespace Skill
{
    public class ShippuuDashInstante : SkillInstance
    {
        public ShippuuDashInstante(ShippuuDashData shippuuDashData) : base(shippuuDashData) { }
        private ShippuuDashData _shippuuDashData => (ShippuuDashData)skillData;

        private SkillContext _contex;
        private Vector3 _endPosition;
        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            _contex = contex;
            _contex.CasterState.DisableMove();
            _endPosition = _contex.CasterState.CasterPosition + _contex.CasterState.CasterDirection * _shippuuDashData.Distance;
            _contex.SkillRunner.WaitTime(Time.deltaTime, Dash);
        }

        private void Dash()
        {
            if ((_endPosition - _contex.CasterState.CasterTransform.position).magnitude <= 0.05f){
                EndDash();
                return;
            }
            _contex.CasterState.CasterTransform.position = Vector3.MoveTowards(_contex.CasterState.CasterTransform.position, _endPosition, _shippuuDashData.Speed * Time.deltaTime);
            _contex.SkillRunner.WaitTime(Time.deltaTime, Dash);
        }
        private void EndDash()
        {
            _contex.CasterState.EnableMove();
        }
    }
}
