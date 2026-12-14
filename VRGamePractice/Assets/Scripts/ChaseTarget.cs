using UnityEngine;
using UnityEngine.AI;

public class ChaseTarget : MonoBehaviour
{
    [SerializeField] private EnemyAnim _anim;
    [SerializeField] private GameObject _point;
    public GameObject _player;
    private NavMeshAgent _agent;
    private bool isMove;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        _agent.SetDestination(_player.transform.position);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        Debug.Log("멈춤");
        _agent.isStopped = true;
        isMove = false;
        _anim.AttackAnim(_agent.isStopped);
        _anim.MoveAnim(isMove);
    }
    private void OnTriggerExit(Collider other)
    {
        if(isDead) return;
        Debug.Log("재 추격");
        _agent.isStopped = false;
        isMove = true;
        _anim.AttackAnim(_agent.isStopped);
        _anim.MoveAnim(isMove);
    }

}
