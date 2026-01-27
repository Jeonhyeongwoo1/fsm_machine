using UnityEngine;

public class LocomotionState : BaseMachineState<Entity>
{
    private readonly int MovmentStateHash = Animator.StringToHash("Movement");
    private readonly int XParamHash = Animator.StringToHash("X");
    private readonly int YParamHash = Animator.StringToHash("Y");
    private IMovable _movable;

    protected override void Initialize()
    {
        base.Initialize();
        
        Entity.TryGetComponent(out _movable);
    }

    public override void Enter()
    {
        Entity.Animator.CrossFadeInFixedTime(MovmentStateHash, CrossFadeDuration);
        _movable.Movement.Activate(true);
    }

    public override void Update()
    {
        var direction = _movable.MovementDirection;
        if (direction == Vector2.zero)
        {
            return;
        }

        _movable.Movement.SetCurrentMovementInputValue(direction);
        SetMovementParamData(direction.x, direction.y);
    }

    public override void Exit()
    {
        _movable.Movement.Activate(false);
    }
        
    private void SetMovementParamData(float x, float y)
    {
        Entity.Animator.SetFloat(XParamHash, x, 0.1f, Time.deltaTime);
        Entity.Animator.SetFloat(YParamHash, y, 0.1f, Time.deltaTime);
    }
}