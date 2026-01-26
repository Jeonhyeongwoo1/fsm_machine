
public interface IAttacker
{
    public ITargetable Target { get; }
    public CombatStatSO CombatData { get; }
    public void PrepareAttack();
    public void Attack();
    public void EndAttack();
}