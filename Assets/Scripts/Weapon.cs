using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public bool IsOn { get; set; }
    private Entity _owner;

    public void SetAttackData(Entity owner)
    {
        _owner = owner;
    }

    public void SetAttack(bool isAttack)
    {
        IsOn = isAttack;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsOn || !other.CompareTag("Entity"))
        {
            return;
        }
        
        if (other.transform == _owner.Transform || other.transform == transform)
        {
            return;
        }

        other.TryGetComponent(out Entity entity);
        entity.TakeDamage(_owner);
    }
}