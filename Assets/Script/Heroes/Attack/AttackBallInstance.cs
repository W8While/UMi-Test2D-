using Heroes;
using Player;
using UnityEngine;

public class AttackBallInstance : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    private BaseStats _target;
    private int _damage;
    private MoveTrigger _trigger;

    public void Init(BaseStats target, int damage)
    {
        _target = target;
        _damage = damage;
        _trigger = GetComponent<MoveTrigger>();
    }

    private void Update()
    {
        if (!_trigger.EnableMove)
            return;
        if (_target.gameObject.activeSelf && gameObject.activeSelf)
            MoveToTarget();
        else
            DestroyObj();
    }

    private void MoveToTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target.transform.position, _moveSpeed * Time.deltaTime);
        if ((transform.position - _target.transform.position).magnitude <= 0.05f)
            GetTarget();
    }
    private void GetTarget()
    {
        _target.GetDamage(_damage);
        DestroyObj();
    }
    private void DestroyObj()
    {
        gameObject.SetActive(false);
        Destroy(gameObject, 1f);
    }
    public void BlockAttackBall()
    {
        DestroyObj();
    }
}
