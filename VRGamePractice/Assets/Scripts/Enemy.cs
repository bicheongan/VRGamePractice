using System.Collections;
using UnityEngine;
using UnityEngine.LowLevel;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyAsset _enemy;
    [SerializeField] private IDamageable _target;
    [SerializeField] private ChaseTarget _toTarget;
    [SerializeField] private float _maxHp;
    [SerializeField] private float _currentHp;
    [SerializeField] private float _attack;
    private EnemyAnim _enemyAnim;
    private bool IsDead;


    private void Awake()
    {
        _enemyAnim = GetComponent<EnemyAnim>();
        _toTarget = GetComponentInParent<ChaseTarget>();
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
            _toTarget.MoveStop();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _target = other.GetComponent<IDamageable>();
        }
    }
    public void AttackPlayer() 
    {
        _target.TakeDamage(_attack);
        Debug.Log("공격");
    }
    public void Die()
    {
        GameManager.Instance._enemyCount--;
        AllDeadCheck();

        Destroy(gameObject);
    }
    private void AllDeadCheck()
    {
        if(GameManager.Instance._enemyCount <= 0)
        {
            Debug.Log("모든 적 사망!");
            GameManager.Instance.GameWin();
        }
    }
}
