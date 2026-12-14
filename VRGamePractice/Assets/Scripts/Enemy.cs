using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyAsset _enemy;
    [SerializeField] private ChaseTarget _target;
    [SerializeField] private float _maxHp;
    [SerializeField] private float _currentHp;
    [SerializeField] private float _attack;
    private EnemyAnim _enemyAnim;
    private bool IsDead;


    private void Awake()
    {
        _enemyAnim = GetComponent<EnemyAnim>();
        _target = GetComponentInParent<ChaseTarget>();
        Init(_enemy);
    }

    private void Init(EnemyAsset enemy)
    {
        _enemy = enemy;
        _maxHp = enemy.MaxHp;
        _currentHp = enemy.MaxHp;
        _attack = enemy.Attack;
    }
    public void TakeDamage(float damage)
    {
        if(IsDead) return;
        if(_currentHp > 0)
        {
            _currentHp -= damage;
        }
        if(_currentHp <= 0)
        {
            IsDead = true;
            _enemyAnim.DieAnim();
            _target.MoveStop();
        }
    }
    //public void Die()
    //{
    //    Destroy(gameObject);
    //}
}
