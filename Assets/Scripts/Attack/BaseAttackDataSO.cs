using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Attack", menuName = "Data/Attack")]
public abstract class BaseAttackDataSO : ScriptableObject
{
    public abstract void Attack(IAttacker attacker);
}