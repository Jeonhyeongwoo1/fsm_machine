using UnityEngine;

[CreateAssetMenu(fileName = "NewStat", menuName = "Data/CombatStat")]
public class CombatStatSO : ScriptableObject
{
    public float MaxHp;
    public float Damage;
    public float AttackInterval;
}