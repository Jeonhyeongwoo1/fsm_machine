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

    // private void AddTransition()
    // {
    //     _fsm.AddTransition<IdleState<Enemy>, DetectState<Enemy>>(() => IsDetected);
    //     _fsm.AddTransition<DetectState<Enemy>, IdleState<Enemy>>(() => !IsDetected);
    //     _fsm.AddTransition<DetectState<Enemy>, CreatureMoveToTargetState<Enemy>>(() =>
    //         IsDetected && CanChaseTarget);
    //     _fsm.AddTransition<CreatureMoveToTargetState, DetectState<Enemy>>(() =>
    //         IsDetected && !CanChaseTarget);
    //     _fsm.AddTransition<CreatureMoveToTargetState<Enemy>, AttackState<Enemy>>(() => CanAttack);
    //     _fsm.AddTransition<AttackState<Enemy>, CreatureMoveToTargetState<Enemy>>(() =>
    //         !CanAttack && CanChaseTarget); 
    // }

    protected override void AddStates()
    {
        base.AddStates();
    }

}