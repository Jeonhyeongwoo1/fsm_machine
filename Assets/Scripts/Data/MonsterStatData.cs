using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "MonsterData", menuName = "Data/MonsterDataSO")]
public class MonsterDataSO : ScriptableObject
{
    public float detectRange = 5f;
    public float aggroRange = 2.5f;
    public float attackRange = 1.5f;
    public MonsterAttackType monsterAttackType;
} 