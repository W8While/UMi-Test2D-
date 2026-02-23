using Heroes;
using UnityEngine;

public class GodHandShield : MonoBehaviour
{
    private Transform _target;
    private Vector3 _positionDifference;
    float _duraction;
    float _currentDuraction;

    public void Init(Transform target, float duraction)
    {
        _target = target;
        _duraction = duraction;
        _positionDifference = transform.position - target.position;
        _currentDuraction = 0;
    }

    private void Update()
    {
        if (_target == null || !gameObject.activeSelf)
        {
            DestroyObj();
            return;
        }
        transform.position = _target.position + _positionDifference;
        _currentDuraction += Time.deltaTime;
        if (_currentDuraction >= _duraction)
            DestroyObj();
    }
    private void DestroyObj()
    {
        gameObject.SetActive(false);
        Destroy(gameObject, 2f);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<AttackBallInstance>())
            collision.GetComponent<AttackBallInstance>().BlockAttackBall();
    }
}
