using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public enum MonsterAttackType
{
    Melee,
    Ranged
}

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : Entity
{
    public bool IsDetected =>
        (Player.transform.position - transform.position).sqrMagnitude < math.pow(_monsterData.detectRange, 2);
    public bool CanChaseTarget =>
        (Player.transform.position - transform.position).sqrMagnitude < math.pow(_monsterData.aggroRange, 2);
    public bool CanAttack =>
        (Player.transform.position - transform.position).sqrMagnitude < math.pow(_monsterData.attackRange, 2) &&
        CanChaseTarget;
    public override ITargetable Target => Player;
    
    public Player Player { get; private set; }

    [SerializeField] private MonsterDataSO _monsterData;
    [SerializeField] private NavMeshAgent _agent;

    protected override void Awake()
    {
        base.Awake(); 
        
        Player = FindFirstObjectByType<Player>();
    }

    protected override void OnChangeState(IState<Entity> toState)
    {
        base.OnChangeState(toState);
        Debug.Log($"Enemy Changed State : {toState.GetType().Name}");
    }

    protected override void AddTransition()
    {
        base.AddTransition();
        _fsm.AddTransition<IdleState, DetectState>(() => IsDetected);
        _fsm.AddTransition<DetectState, IdleState>(() => !IsDetected);
        _fsm.AddTransition<DetectState, CreatureMoveToTargetState>(() =>
            IsDetected && CanChaseTarget);
        _fsm.AddTransition<CreatureMoveToTargetState, DetectState>(() =>
            IsDetected && !CanChaseTarget);
        _fsm.AddTransition<CreatureMoveToTargetState, EntityAttackState>(() => CanAttack);
        _fsm.AddTransition<EntityAttackState, CreatureMoveToTargetState>(() =>
            !CanAttack && CanChaseTarget); 
    }

    protected override void AddStates()
    {
        base.AddStates();
        _fsm.AddState<IdleState>();
        _fsm.AddState<DetectState>();
        _fsm.AddState<CreatureMoveToTargetState>();
        _fsm.AddState<EntityAttackState>();
        
        _fsm.SetStartState<IdleState>();
    }
}