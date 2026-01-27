using UnityEngine;

public class Player : Entity, IMovable
{
    public MovementData MovementData => _movementData ??= new();
    public Vector2 MovementDirection { get; set; }
    public PlayerMovement Movement => _movement;
    public bool IsAttackedFinished { get; set; }

    [SerializeField] private InputActionSO _inputActionSO;
    [SerializeField] private PlayerMovement _movement;

    private MovementData _movementData;

    protected override void Awake()
    {
        base.Awake();
        
        _movement.Initialize(this);
    }

    protected override void OnChangeState(IState<Entity> toState)
    {
        Debug.Log($"Player Changed State : {toState.GetType().Name}");
    }
    
    protected override void OnEnable()
    {
        _inputActionSO.MoveEvent += OnMove;
        _inputActionSO.AttackEvent += OnAttack;
    }

    protected override void OnDisable()
    {
        _inputActionSO.MoveEvent -= OnMove;
        _inputActionSO.AttackEvent -= OnAttack;
    }

    private void OnAttack()
    {
        Debug.Log("Attack");
        // _fsm.ExecuteCommand<PlayerAttackState<PlayerController>>();
    }

    private void OnMove(Vector2 movementValue)
    {
        MovementDirection = movementValue;
    }

    protected override void OnDead()
    {
        _isDead = true;
        _movement.Activate(false);
    }

    protected override void AddStates()
    {
        base.AddStates();
        
        _fsm.AddState<LocomotionState>();
        _fsm.AddState<PlayerAttackState>();
        _fsm.AddState<IdleState>();
        
        _fsm.SetStartState<IdleState>();
    }

    protected override void AddTransition()
    {
        base.AddTransition();
        _fsm.AddTransition<IdleState, LocomotionState>(() =>
            MovementDirection != Vector2.zero);
        _fsm.AddTransition<LocomotionState, IdleState>(() =>
            MovementDirection == Vector2.zero);
        _fsm.AddTransition<PlayerAttackState, IdleState>(() =>
            IsAttackedFinished && MovementDirection == Vector2.zero);
        _fsm.AddTransition<PlayerAttackState, LocomotionState>(() =>
            IsAttackedFinished && MovementDirection != Vector2.zero);
    }

    public override void PrepareAttack()
    {
        base.PrepareAttack();
        IsAttackedFinished = false;
    }

    public override void EndAttack()
    {
        base.EndAttack();
        IsAttackedFinished = true;
    }
}