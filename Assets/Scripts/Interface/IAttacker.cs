using UnityEngine;

public interface IAttacker
{
    public bool CanChaseTarget { get; }
    public bool IsDetected { get; }
    public ITargetable Target { get; }
    public Vector3 OriginPosition { get; }
    public Transform Transform { get; }
    public CombatStatSO Data { get; }
    public Transform ShootPointTransform { get; }
    public void Attack();
}