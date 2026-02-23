using Skill;
using UnityEngine;

namespace Player
{
    public class HutController : MonoBehaviour
    {
        [SerializeField] private Color[] _hutColors;

        [SerializeField] private StandController _standController;
        [SerializeField] private SpriteRenderer _hut;

        private void Awake()
        {
            _standController.StandChangeEvent += StandChange;
        }

        private void StandChange(int index, StandData standController)
        {
            if (index >= _hutColors.Length)
                return;
            _hut.color = _hutColors[index];
        }
    }
}
