using UnityEngine;

namespace Skill
{
    public class EmperorPenguinInstante : SkillInstance
    {
        public EmperorPenguinInstante(EmperorPenguinData emperorPenguinData) : base(emperorPenguinData) { }
        private EmperorPenguinData _emperorPenguinData => (EmperorPenguinData)skillData;

        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            float angleZ = Mathf.Atan2(contex.CasterState.CasterDirection.y, contex.CasterState.CasterDirection.x) * Mathf.Rad2Deg;
            angleZ -= 90; 

            GameObject penguin = Object.Instantiate(_emperorPenguinData.EmperorPenguinObject, contex.CasterState.CasterPosition + contex.CasterState.CasterDirection, Quaternion.Euler(0, 0, angleZ));
            for (int i = 0; i < penguin.transform.childCount; i++)
                if (penguin.transform.GetChild(i).TryGetComponent<PenguinMove>(out PenguinMove penguinMove))
                    penguinMove.Init(_emperorPenguinData);
        }
    }
}
