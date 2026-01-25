public interface IState<TEntity>
{
    public void Initialize(TEntity owner);
    public void Enter();
    public void Update();
    public void Exit();
}