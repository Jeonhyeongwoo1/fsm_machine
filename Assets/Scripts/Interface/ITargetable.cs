
using UnityEngine;

public interface ITargetable
{
    public bool IsDead { get; }
    public Vector3 Position { get; }
    public void TakeDamage(IAttacker attacker);
}