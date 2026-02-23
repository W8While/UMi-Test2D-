using Heroes;
using Slill;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    public class KillerSlideInstance : SkillInstance
    {
        public KillerSlideInstance(KillerSlideData killerSlideData) : base(killerSlideData) { }
        private KillerSlideData _killerSlideData => (KillerSlideData)skillData;
        private SkillContext _contex;
        private Vector3 _endPosition;
        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            List<HeroesSkillTrigger> heroesInRadius = contex.WorldState.GetEnemyInVision(_killerSlideData.MaxDistance, 20);
            if (heroesInRadius.Count == 0)
                return;
            HeroesSkillTrigger _longerHeroes = heroesInRadius[0];
            float maxMagnitude = (contex.CasterState.CasterTransform.position - _longerHeroes.transform.position).magnitude;
            foreach (HeroesSkillTrigger heroesSkillTrigger in heroesInRadius)
            {
                float distance = (contex.CasterState.CasterTransform.position - heroesSkillTrigger.transform.position).magnitude;
                if (maxMagnitude <= distance)
                {
                    _longerHeroes = heroesSkillTrigger;
                    maxMagnitude = distance;
                    continue;
                }
            }
            Vector3 direction = (_longerHeroes.transform.position - contex.CasterState.CasterTransform.position);
            Vector3 endPos = _longerHeroes.transform.position + direction;

            _contex = contex;
            _contex.CasterState.DisableMove();
            _contex.CasterState.DisableCollisionLayer("Enemy", "Player");
            _endPosition = endPos;
            _contex.SkillRunner.WaitTime(Time.deltaTime, Slide);
        }

        private void Slide()
        {
            if ((_endPosition - _contex.CasterState.CasterTransform.position).magnitude <= 0.05f)
            {
                EndSlide();
                return;
            }
            _contex.CasterState.CasterTransform.position = Vector3.MoveTowards(_contex.CasterState.CasterTransform.position, _endPosition, _killerSlideData.Speed * Time.deltaTime);
            _contex.SkillRunner.WaitTime(Time.deltaTime, Slide);
        }

        private void EndSlide()
        {
            _contex.CasterState.EnableCollisionLayer("Enemy", "Player");
            _contex.CasterState.EnableMove();
        }
    }
}
