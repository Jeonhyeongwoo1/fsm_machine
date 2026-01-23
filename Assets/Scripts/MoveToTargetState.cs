using UnityEngine;
using UnityEngine.AI;

public class MoveToTargetState<TEntity> : BaseMachineState<TEntity> where TEntity : MonoBehaviour
{
    private Animator _animator;
    private NavMeshAgent _agent;
    private IAttacker _attacker;
    private float _pathUpdateTimer;
    
    private readonly int MoveAnimatorHash = Animator.StringToHash("IsMove");
    private const float PATH_UPDATE_RATE = 0.2f;

    protected override void Initialize()
    {
        Owner.TryGetComponent(out _animator);
        Owner.TryGetComponent(out _agent);
        Owner.TryGetComponent(out _attacker);
    }

    public override void Enter()
    {
        _pathUpdateTimer = 0f;
        _agent.isStopped = false; 
        UpdateDestination();
    }

    public override void Update()
    {
        if (_attacker.Target == null || _attacker.Target.IsDead)
        {
            _agent.isStopped = true;
            _animator.SetBool(MoveAnimatorHash, false);
            return;
        }
        
        if (_attacker.IsDetected && !_attacker.CanChaseTarget)
        {
            _agent.isStopped = true;
            _animator.SetBool(MoveAnimatorHash, false); 
            RotateTowardsTarget(); 
            return; 
        }

        if (_attacker.IsDetected && _attacker.CanChaseTarget)
        {
            _agent.isStopped = false;
            _animator.SetBool(MoveAnimatorHash, true); 
            _pathUpdateTimer += Time.deltaTime;
            if (_pathUpdateTimer >= PATH_UPDATE_RATE)
            {
                UpdateDestination();
                _pathUpdateTimer = 0f;
            }
        }
    }

    public override void Exit()
    {
        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath(); // 경로 초기화 (선택 사항)
        }
        
        _animator.SetBool(MoveAnimatorHash, false);
    }

    private void UpdateDestination()
    {
        if (_attacker.Target != null)
        {
            _agent.SetDestination(_attacker.Target.Position);
        }
    }
    
    private void RotateTowardsTarget()
    {
        Vector3 direction = (_attacker.Target.Position - Owner.transform.position).normalized;
        direction.y = 0; 
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            Owner.transform.rotation = Quaternion.Slerp(Owner.transform.rotation, lookRotation, 10f * Time.deltaTime);
        }
    }
}