using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Attack", menuName = "Data/Attack/Melee")]
public class MeleeAttackDataSo : BaseAttackDataSO
{
    public override void Attack(IAttacker attacker)
    {
        if (!attacker.IsTargetValid())
        {
            return;
        }

        attacker.Target.TakeDamage(attacker);
    }
}