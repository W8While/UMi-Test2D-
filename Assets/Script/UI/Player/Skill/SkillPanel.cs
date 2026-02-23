using Skill;
using UnityEngine;
using UnityEngine.UI;

namespace PlayerUi
{
    public class SkillPanel : MonoBehaviour
    {
        [SerializeField] private Image[] _skills;

        [SerializeField] private StandController _standController;

        private void Awake()
        {
            _standController.StandChangeEvent += StandChange;
        }

        private void StandChange(int index, StandData skillController)
        {
            int i = 0;
            for (i = 0; i < skillController.AllSkills.Count; i++)
            {
                _skills[i].gameObject.SetActive(true);
                _skills[i].sprite = skillController.AllSkills[i].SkillData.Sprite;
            }
            for (int k = i; k < _skills.Length; k++)
                _skills[k].gameObject.SetActive(false);
        }
    }
}
