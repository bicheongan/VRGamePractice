using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyAsset _enemy;
    [SerializeField] private float _maxHp;
    [SerializeField] protected float _currentHp;
    private bool IsDead;


    private void Awake()
    {
        Init(_enemy);
    }

    private void Init(EnemyAsset enemy)
    {
        _enemy = enemy;
        _maxHp = enemy.MaxHp;
        _currentHp = enemy.MaxHp;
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
            Destroy(gameObject);
        }
    }
}
