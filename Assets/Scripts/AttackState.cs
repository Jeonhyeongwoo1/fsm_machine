using UnityEngine;

public class AttackState<TEntity> : BaseMachineState<TEntity> where TEntity : MonoBehaviour
{
    private float _attackElapsed = 0;
    private Animator _animator;
    private IAttacker _attackable;

    private readonly int AttackAnimatorHash = Animator.StringToHash("Attack");

    protected override void Initialize()
    {
        Owner.TryGetComponent(out _animator);
        Owner.TryGetComponent(out _attackable);   
    }

    public override void Enter()
    {
        _attackElapsed = _attackable.Data.AttackInterval;
    }

    public override void Update()
    {
        if (_attackable.Target.IsDead)
        {
            return;
        }
        
        if (_attackElapsed >= _attackable.Data.AttackInterval)
        {
            _attackElapsed = 0;
            _attackable.Target.TakeDamage(_attackable);
            _animator.SetTrigger(AttackAnimatorHash);
        }
    
        _attackElapsed += Time.deltaTime;
    }

    public override void Exit()
    {
        _attackElapsed = 0;
    }
}