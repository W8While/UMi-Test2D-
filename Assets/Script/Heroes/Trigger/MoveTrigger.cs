using UnityEngine;

namespace Heroes
{
    public class MoveTrigger : MonoBehaviour
    {
        private bool _enableMove;
        public bool EnableMove => _enableMove;

        private void Awake()
        {
            _enableMove = true;
        }

        public void OnEnableMove()
        {
            _enableMove = true;
        }

        public void OnDisableMove()
        {
            _enableMove = false;
        }
    }
}
