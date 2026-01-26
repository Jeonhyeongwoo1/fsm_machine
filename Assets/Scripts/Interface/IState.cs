public interface IState<TEntity>
{
    public void Initialize(MachineStateBehaviour<TEntity> owner, TEntity entity);
    public void Enter();
    public void Update();
    public void Exit();
}