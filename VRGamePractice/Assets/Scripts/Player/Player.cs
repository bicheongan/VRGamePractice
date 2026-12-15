using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    [SerializeField]private float _maxHp;
    [SerializeField] private float _hp;
    public float MaxHp => _maxHp;
    public float HP => _hp;
    private bool _isDead;
    private void Awake()
    {
        _hp = _maxHp;
    }

    public void TakeDamage(float damage)
    {
        if (_isDead) return;
        if (_hp > 0)
        {
            _hp -= damage;
        }
        if (_hp <= 0) 
        {
            GameManager.Instance.GameOver();
        }
    }
}
