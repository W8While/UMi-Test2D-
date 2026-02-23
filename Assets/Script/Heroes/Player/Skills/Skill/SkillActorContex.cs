using Enemy;
using Heroes;
using Player;
using System.Collections.Generic;
using UnityEngine;

namespace Skill
{
    public class SkillActorContex : MonoBehaviour, ICasterState, IWorldState
    {
        public Transform CasterTransform => transform;
        public Vector2 CasterPosition => transform.position;
        public Vector2 CasterDirection => GetComponent<PlayerMove>().CurrentDirection;

        public void DisableMove()
        {
            GetComponent<PlayerMove>().DisableMove();
        }

        public void EnableMove()
        {
            GetComponent<PlayerMove>().EnableMove();
        }

        public void DisableCollisionLayer(string layer1, string layer2)
        {
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer(layer1), LayerMask.NameToLayer(layer2), true);
        }
        public void EnableCollisionLayer(string layer1, string layer2)
        {
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer(layer1), LayerMask.NameToLayer(layer2), false);
        }

        public List<HeroesSkillTrigger> GetEnemyArea(float radius)
        {
            List<HeroesSkillTrigger> targets = new List<HeroesSkillTrigger>();
            Collider2D[] cols = Physics2D.OverlapCircleAll(CasterPosition, radius);
            foreach (Collider2D col in cols)
                if (col.TryGetComponent<HeroesSkillTrigger>(out HeroesSkillTrigger target))
                    targets.Add(target);
            return targets;
        }

        public List<HeroesSkillTrigger> GetEnemyInVision(float radius, float visionDegree = 45)
        {
            List<HeroesSkillTrigger> targets = new List<HeroesSkillTrigger>();
            List<HeroesSkillTrigger> targetInVision = new List<HeroesSkillTrigger>();
            targets = GetEnemyArea(radius);
            foreach (HeroesSkillTrigger target in targets) 
            {
                Vector2 enemyVector = (new Vector2(target.transform.position.x, target.transform.position.y) - CasterPosition).normalized;
                float angel = Vector2.Angle(CasterDirection, enemyVector);
                if (angel <= visionDegree)
                    targetInVision.Add(target);
            }
            return targetInVision;
        }

        public List<T> GetComponentInVision<T>(float radius, float visionDegree = 45) where T:MonoBehaviour
        {
            List<T> targets = new List<T>();
            List<T> targetInVision = new List<T>();
            Collider2D[] cols = Physics2D.OverlapCircleAll(CasterPosition, radius);
            foreach (Collider2D col in cols)
                if (col.TryGetComponent<T> (out T target))
                    targets.Add(target);
            foreach (T target in targets)
            {
                Vector2 enemyVector = (new Vector2(target.transform.position.x, target.transform.position.y) - CasterPosition).normalized;
                float angel = Vector2.Angle(CasterDirection, enemyVector);
                if (angel <= visionDegree)
                    targetInVision.Add(target);
            }
            return targetInVision;
        }

        public List<MoveTrigger> GetMoveTargetArea(float radius)
        {
            List<MoveTrigger> targets = new List<MoveTrigger>();
            Collider2D[] cols = Physics2D.OverlapCircleAll(CasterPosition, radius);
            foreach (Collider2D col in cols)
                if (col.TryGetComponent<MoveTrigger>(out MoveTrigger target))
                    targets.Add(target);
            return targets;
        }
    }

}


