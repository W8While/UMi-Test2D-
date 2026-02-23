using UnityEngine;
using UnityEngine.UI;


namespace Heroes.Ui
{
    public class HeroesHp : MonoBehaviour
    {
        [SerializeField] private BaseStats _baseStats;
        [SerializeField] private Slider _healtPointSlider;


        private void Awake()
        {
            _healtPointSlider.value = 1;
            _baseStats.HpChange += HealtPointChage;
        }

        private void HealtPointChage(int newHp, int maxHp)
        {
            _healtPointSlider.value = (float)newHp / maxHp;
        }

        private void OnDestroy()
        {
            _baseStats.HpChange -= HealtPointChage;
        }
    }
}
