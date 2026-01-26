using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public bool IsOn { get; set; }
    private IEntity _owner;

    public void SetAttackData(IEntity owner)
    {
        _owner = owner;
    }

    public void SetAttack(bool isAttack)
    {
        IsOn = isAttack;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsOn)
        {
            return;
        }
        
        if (other.transform == _owner.Transform)
        {
            return;
        }

        other.TryGetComponent(out ITargetable targetable);
        _owner.Transform.TryGetComponent(out IAttacker attacker);
        targetable.TakeDamage(attacker);
    }
}