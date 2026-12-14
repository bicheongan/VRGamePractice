using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private void Awake()
    {
        CacheComponent();
    }

    public void MoveAnim(bool isWalk)
    {
        _animator.SetBool("Walk", isWalk);
    }
    public void AttackAnim(bool isAttack)
    {
        _animator.SetBool("Attack", isAttack);
    }
    public void DieAnim()
    {
        _animator.SetTrigger("Die");
    }

    private void CacheComponent()
    {
        _animator = GetComponent<Animator>();
    }
}
