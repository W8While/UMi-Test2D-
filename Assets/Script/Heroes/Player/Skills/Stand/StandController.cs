using System;
using System.Collections.Generic;
using UnityEngine;


namespace Skill
{
    public class StandController : MonoBehaviour
    {
        [SerializeField] GlobalInputController _globalInputController;

        [SerializeField] private List<StandData> _standsData;
        private StandData _currentStand;
        
        [SerializeField] private SkillActorContex _targetSkillState;
        [SerializeField] private SkillRunner _skillRunner;

        public Action<int, StandData> StandChangeEvent;

        private void OnEnable()
        {
            _globalInputController.StandChange += StandChange;
            _globalInputController.SkillUse += SkillUse;
        }

        private void Awake()
        {
            foreach (StandData skillController in _standsData)
                skillController.SetSkills();
        }
        private void StandChange(int obj)
        {
            obj--;
            if (obj >= _standsData.Count)
                return;
            _currentStand = _standsData[obj];
            StandChangeEvent?.Invoke(obj, _currentStand);
        }

        private void SkillUse(int obj)
        {
            obj--;
            if (_currentStand == null)
                return;
            SkillContext skillContext = new SkillContext((ICasterState)_targetSkillState, (IWorldState)_targetSkillState, (ISkillRunner)_skillRunner);
            _currentStand.UseSkill(obj, skillContext);
        }

        private void OnDisable()
        {
            _globalInputController.StandChange -= StandChange;
            _globalInputController.SkillUse -= StandChange;
        }
    }
}
