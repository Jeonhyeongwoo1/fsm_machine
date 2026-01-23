public abstract class BaseMachineState<TEntity> : IState<TEntity>
{
    protected TEntity Owner { get; private set; }
    
    public void Initialize(TEntity owner)
    {
        Owner = owner;
        Initialize();
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();

    protected virtual void Initialize() { }
}