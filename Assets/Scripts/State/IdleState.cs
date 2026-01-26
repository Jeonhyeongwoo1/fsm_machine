using UnityEngine;

public class IdleState<TEntity> : BaseMachineState<TEntity> where TEntity : IEntity
{
    private readonly int IdleHash = Animator.StringToHash("Idle");
    
    public override void Enter()
    {
        // bool isOriginPosition = (_attackable.Transform.position - _attackable.OriginPosition).sqrMagnitude > 0.1f;
        Entity.Animator.CrossFadeInFixedTime(IdleHash, CrossFadeDuration);
    }

    public override void Update()
    {
        // bool isFarFromOrigin = (_attackable.Transform.position - _attackable.OriginPosition).sqrMagnitude > 0.1f;
        // if (isFarFromOrigin)
        // {
        //     _agent.SetDestination(_attackable.OriginPosition);
        // }
    }

    public override void Exit()
    {
    }
}