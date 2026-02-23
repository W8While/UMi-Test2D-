using UnityEngine;
using Heroes;

namespace Player
{
    public class GlobalPlayerController : MonoBehaviour
    {
        [SerializeField] private BaseStats _player;

        private void OnEnable()
        {
            _player.Dead += _player_Dead;
        }

        private void _player_Dead(BaseStats obj)
        {
            _player.gameObject.SetActive(false);
            Destroy(_player.gameObject, 5f);
        }

        private void OnDisable()
        {
            _player.Dead -= _player_Dead;
        }
    }
}

