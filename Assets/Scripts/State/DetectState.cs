using UnityEngine;

public class DetectState<TEntity> : BaseMachineState<TEntity> where TEntity : IEntity, IAttacker
{
    private readonly int IdleStateHash = Animator.StringToHash("Idle");
    
    public override void Enter()
    {
        Entity.Animator.CrossFadeInFixedTime(IdleStateHash, CrossFadeDuration);
    }

    public override void Update()
    {
        RotateTowardsTarget(); 
    }

    public override void Exit()
    {
    }
    
    private void RotateTowardsTarget()
    {
        Vector3 direction = (Entity.Target.Position - Entity.Transform.position).normalized;
        direction.y = 0; 
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            Entity.Transform.rotation = Quaternion.Slerp(Entity.Transform.rotation, lookRotation, 10f * Time.deltaTime);
        }
    }
}