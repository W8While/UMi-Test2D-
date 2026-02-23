using System.Collections;
using UnityEngine;
using System;

namespace Skill
{
    public class FireTornadoInstante : SkillInstance
    {
        public FireTornadoInstante(FireTornadoData fireTornadoData) : base(fireTornadoData) { }
        private FireTornadoData _fireTornadoData => (FireTornadoData)skillData;

        private SkillContext _context;

        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            contex.CasterState.DisableMove();
            _context = contex;
            contex.SkillRunner.WaitTime(_fireTornadoData.PreparationTime, EndCast);
        }

        private void EndCast()
        {
            GameObject fireTornadoBallObject = UnityEngine.Object.Instantiate(_fireTornadoData.FireTornadoObject, _context.CasterState.CasterPosition, Quaternion.identity);
            FireTornadoBall fireTornadoBall = fireTornadoBallObject.GetComponent<FireTornadoBall>();
            Vector3 endPosition = Vector3.zero;
            endPosition = _context.CasterState.CasterPosition + _context.CasterState.CasterDirection * _fireTornadoData.Distance;
            fireTornadoBall.Init(endPosition, _fireTornadoData.Damage, _fireTornadoData.BallSpeed, _fireTornadoData.DamageRadius);
            _context.CasterState.EnableMove();
        }
    }
}
