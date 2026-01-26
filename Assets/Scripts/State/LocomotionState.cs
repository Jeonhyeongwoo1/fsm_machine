using UnityEngine;

public class LocomotionState<TEntity> : BaseMachineState<TEntity> where TEntity : IEntity, IMovable
{
    private readonly int MovmentStateHash = Animator.StringToHash("Movement");
    private readonly int XParamHash = Animator.StringToHash("X");
    private readonly int YParamHash = Animator.StringToHash("Y");

    public override void Enter()
    {
        Entity.Animator.CrossFadeInFixedTime(MovmentStateHash, CrossFadeDuration);
        Entity.Movement.Activate(true);
    }

    public override void Update()
    {
        var direction = Entity.MovementDirection;
        if (direction == Vector2.zero)
        {
            return;
        }

        Entity.Movement.SetCurrentMovementInputValue(direction);
        SetMovementParamData(direction.x, direction.y);
    }

    public override void Exit()
    {
        Entity.Movement.Activate(false);
    }
        
    private void SetMovementParamData(float x, float y)
    {
        Entity.Animator.SetFloat(XParamHash, x, 0.1f, Time.deltaTime);
        Entity.Animator.SetFloat(YParamHash, y, 0.1f, Time.deltaTime);
    }
}