using UnityEngine;
using UnityEngine.AI;

public class CreatureMoveToTargetState : BaseMachineState<Entity>
{
    private const float PATH_UPDATE_RATE = 0.2f;
    private readonly int MovmentStateHash = Animator.StringToHash("Movement");
    private readonly int XParamHash = Animator.StringToHash("X");
    private readonly int YParamHash = Animator.StringToHash("Y");

    private NavMeshAgent _agent;
    private float _pathUpdateTimer;

    protected override void Initialize()
    {
        Entity.Transform.TryGetComponent(out _agent);
    }

    public override void Enter()
    {
        _pathUpdateTimer = 0f;
        UpdateDestination();
        Entity.Animator.CrossFadeInFixedTime(MovmentStateHash, CrossFadeDuration);
    }

    public override void Update()
    {
        // if (!Owner.IsTargetValid())
        // {
        //     Owner.Agent.isStopped = true;
        //     Owner.Animator.CrossFadeInFixedTime(IdleStateHash, CrossFadeDuration);
        //     return;
        // }

        Vector3 agentVelocity = _agent.velocity;
        Vector3 localVelocity = Entity.Transform.InverseTransformDirection(agentVelocity);
        SetMovementParamData(localVelocity.x, localVelocity.z);
        _pathUpdateTimer += Time.deltaTime;
        if (_pathUpdateTimer >= PATH_UPDATE_RATE)
        {
            UpdateDestination();
            _pathUpdateTimer = 0f;
        }
    }

    private void SetMovementParamData(float x, float y)
    {
        Entity.Animator.SetFloat(XParamHash, x, 0.1f, Time.deltaTime);
        Entity.Animator.SetFloat(YParamHash, y, 0.1f, Time.deltaTime);
    }

    public override void Exit()
    {
        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath(); // 경로 초기화 (선택 사항)
        }
    }

    private void UpdateDestination()
    {
        if (Entity.Target != null)
        {
            _agent.SetDestination(Entity.Target.Position);
        }
    }
}