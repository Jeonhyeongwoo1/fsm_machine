using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public enum MonsterAttackType
{
    Melee,
    Ranged
}

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(CapsuleCollider))]
public class MonsterController : CreatureController, IAttacker
{
    public bool IsDetected =>
        (Player.transform.position - transform.position).sqrMagnitude < math.pow(_monsterData.detectRange, 2);

    public bool CanChaseTarget =>
        (Player.transform.position - transform.position).sqrMagnitude < math.pow(_monsterData.aggroRange, 2);

    public bool IsPossibleAttack =>
        (Player.transform.position - transform.position).sqrMagnitude < math.pow(_monsterData.attackRange, 2) &&
        CanChaseTarget;

    public ITargetable Target => Player;
    public Vector3 OriginPosition => _originPosition;
    public Transform Transform => transform;
    public CombatStatSO Data => _combatStatData;
    public PlayerController Player { get; private set; }

    public Transform ShootPointTransform => _shootPointTransform;

    private MachineStateBehaviour<MonsterController> _fsm;
    
    private Vector3 _originPosition;
    private Animator _animator;
    
    [SerializeField] private MonsterDataSO _monsterData;
    [SerializeField] private CombatStatSO _combatStatData;
    [SerializeField] private BaseAttackDataSO _attackDataData;
    [SerializeField] private Transform _shootPointTransform;
    
    private readonly int AttackAnimatorHash = Animator.StringToHash("Attack");
    
    private void Awake()
    {
        _fsm = new MachineStateBehaviour<MonsterController>();
        _fsm.Initialize(this, OnChangeState);

        Player = FindFirstObjectByType<PlayerController>();
        _originPosition = transform.position;

        TryGetComponent(out _animator);
    }

    private void Start()
    {
        AddStates();
    }

    private void OnChangeState(IState<MonsterController> toState)
    {
        Debug.Log($"Changed State : {toState.GetType().Name}");
    }

    private void Update()
    {
        _fsm?.Update();
    }

    private void AddStates()
    {
        _fsm.AddState<IdleState<MonsterController>, MoveToTargetState<MonsterController>>(
            () => !Player.IsDead && IsDetected, 0);
        _fsm.AddState<MoveToTargetState<MonsterController>, IdleState<MonsterController>>(
            () => !IsDetected && !CanChaseTarget && !Player.IsDead, 0);
        _fsm.AddState<MoveToTargetState<MonsterController>, AttackState<MonsterController>>(() => IsPossibleAttack);
        _fsm.AddState<AttackState<MonsterController>, IdleState<MonsterController>>(() => Player.IsDead);
        _fsm.AddState<AttackState<MonsterController>, MoveToTargetState<MonsterController>>(() =>
            !Player.IsDead && !IsPossibleAttack);
        
        _fsm.AddCompletionState();
    }
    
    public void Attack()
    {
        _attackDataData.Attack(this);
        _animator.SetTrigger(AttackAnimatorHash);   
    }
}