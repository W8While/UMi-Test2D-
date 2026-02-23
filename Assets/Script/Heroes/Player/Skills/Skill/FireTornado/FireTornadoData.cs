using UnityEngine;

namespace Skill
{
    [CreateAssetMenu(fileName = "FireTornadoData", menuName = "Skill/FireTornadoData")]
    public class FireTornadoData : SkillData
    {
        [SerializeField] private int _damage;
        public int Damage => _damage;
        [SerializeField] private float _preparationTime;
        public float PreparationTime => _preparationTime;
        [SerializeField] private GameObject _fireTornadoObject;
        public GameObject FireTornadoObject => _fireTornadoObject;
        [SerializeField] private float _damageRadius;
        public float DamageRadius => _damageRadius;
        [SerializeField] private float _distance;
        public float Distance => _distance;
        [SerializeField] private float _ballSpeed;
        public float BallSpeed => _ballSpeed;

        public override SkillInstance GetSkillInstance()
        {
            return new FireTornadoInstante(this);
        }
    }
}
