using UnityEngine;

public class AttackState<TEntity> : BaseMachineState<TEntity> where TEntity : MonoBehaviour
{
    private float _attackElapsed = 0;
    private IAttacker _attackable;

    protected override void Initialize()
    {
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
            _attackable.Attack();
        }
    
        _attackable.Transform.LookAt(_attackable.Target.Transform);
        _attackElapsed += Time.deltaTime;
    }

    public override void Exit()
    {
        _attackElapsed = 0;
    }
}