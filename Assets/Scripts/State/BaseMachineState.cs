using UnityEngine;

public abstract class BaseMachineState<TEntity> : IState<TEntity>
{
    protected TEntity Entity { get; private set; }
    protected MachineStateBehaviour<TEntity> Owner { get; private set; }
    protected const float CrossFadeDuration = 0.1f;
    
    public void Initialize(MachineStateBehaviour<TEntity> owner, TEntity entity)
    {
        Entity = entity;
        Owner = owner;    
        
        Initialize();
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();

    protected virtual void Initialize() { }
    
    protected float GetNormalizedTime(Animator animator, string tag)
    {
        AnimatorStateInfo currentInfo = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo(0);

        if (animator.IsInTransition(0) && nextInfo.IsTag(tag))
        {
            return nextInfo.normalizedTime;
        }
        else if (!animator.IsInTransition(0) && currentInfo.IsTag(tag))
        {
            return currentInfo.normalizedTime;
        }
        else
        {
            return 0f;
        }
    }
}