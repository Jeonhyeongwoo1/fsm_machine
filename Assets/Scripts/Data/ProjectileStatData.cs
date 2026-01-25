using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileStatData", menuName = "Data/ProjectileStatData")]
public class ProjectileStatData : ScriptableObject
{
    public float projectileSpeed = 5f;
    public float lifecycle = 3f;
}