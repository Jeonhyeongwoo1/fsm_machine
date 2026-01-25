using UnityEngine;

[CreateAssetMenu(fileName = "Attack", menuName = "Data/Attack/Projectile")]
public class ProjectileAttackDataSo : BaseAttackDataSO
{
    [SerializeField] private Projectile _projectilePrefab;

    public override void Attack(IAttacker attacker)
    {
        Projectile projectile =
            Instantiate(_projectilePrefab, attacker.ShootPointTransform.position, Quaternion.identity);
        projectile.Initialize(attacker);
        projectile.Shoot();
    }
}