using UnityEngine;

namespace Skill
{
    public class DarkMistinstance : SkillInstance
    {
        public DarkMistinstance (DarkMistData darkMistData) : base(darkMistData) { }
        private DarkMistData _darkMistData => (DarkMistData)skillData;

        public override void OnAdded(SkillContext contex)
        {
            throw new System.NotImplementedException();
        }

        public override void OnUse(SkillContext contex)
        {
            GameObject field = Object.Instantiate(_darkMistData.DarkMistObject, contex.CasterState.CasterPosition, Quaternion.identity);
            field.GetComponent<DarkMistField>().Init(_darkMistData);
        }
    }
}
