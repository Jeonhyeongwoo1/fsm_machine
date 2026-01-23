using UnityEngine;
using UnityEngine.AI;

public class IdleState<TEntity> : BaseMachineState<TEntity> where TEntity : MonoBehaviour
{
    private NavMeshAgent _agent;
    private IAttacker _attackable;
    private Animator _animator;
    private readonly int MoveAnimatorHash = Animator.StringToHash("IsMove");
    
    protected override void Initialize()
    {  
        Owner.TryGetComponent(out _animator);
        Owner.TryGetComponent(out _agent);
        Owner.TryGetComponent(out _attackable);
    }

    public override void Enter()
    {
        bool isOriginPosition = (_attackable.Transform.position - _attackable.OriginPosition).sqrMagnitude > 0.1f;
        _agent.isStopped = !isOriginPosition;
    }

    public override void Update()
    {
        bool isFarFromOrigin = (_attackable.Transform.position - _attackable.OriginPosition).sqrMagnitude > 0.1f;
        _animator.SetBool(MoveAnimatorHash, !isFarFromOrigin);
        if (isFarFromOrigin)
        {
            _agent.SetDestination(_attackable.OriginPosition);
        }
    }

    public override void Exit()
    {
    }
}