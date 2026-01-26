using UnityEngine;

public class PlayerAttackState<TEntity> : BaseMachineState<TEntity> where TEntity : Player
{
    private float _attackElapsed = 0;
    private readonly int AttackAnimatorHash = Animator.StringToHash("Attack 01");

    public override void Enter()
    {
        Entity.Movement.Activate(false);
        
        _attackElapsed = Entity.CombatData.AttackInterval;
        Entity.Animator.CrossFadeInFixedTime(AttackAnimatorHash, CrossFadeDuration);
        Entity.PrepareAttack();
    }

    public override void Update()
    {
        float normalizedTime = GetNormalizedTime(Entity.Animator, "Attack");
        if (normalizedTime >= 1.0f && _attackElapsed >= Entity.CombatData.AttackInterval)
        {
            StartAttack();
            _attackElapsed = 0;
        }

        _attackElapsed += Time.deltaTime;
    }

    private void StartAttack()
    {
        Entity.Animator.CrossFadeInFixedTime(AttackAnimatorHash, CrossFadeDuration);
        Entity.Attack();
    }
    
    public override void Exit()
    {
        _attackElapsed = 0;
        Entity.EndAttack();
    }

    private ITargetable FindNearestTarget()
    {
        
        return null;
    }
}