using Enemy;
using System.Collections.Generic;
using UnityEngine;
using Heroes;
using System;

namespace Skill
{
    public interface ICasterState
    {
        public Transform CasterTransform { get; }
        public Vector2 CasterPosition { get; }
        public Vector2 CasterDirection { get; }
        public void DisableMove();
        public void EnableMove();
        public void DisableCollisionLayer(string layer1, string layer2){}
        public void EnableCollisionLayer(string layer1, string layer2){}
    }

    public interface IWorldState
    {
        public List<HeroesSkillTrigger> GetEnemyArea(float radius);
        public List<MoveTrigger> GetMoveTargetArea(float radius);
        public List<HeroesSkillTrigger> GetEnemyInVision(float radius, float visionDegree = 45);
        public List<T> GetComponentInVision<T>(float radius, float visionDegree = 45) where T : MonoBehaviour;
    }
    public interface ISkillRunner
    {
        public void WaitTime(float time, Action callback);
    }
}