using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private IAttacker _owner;
    private Transform _target;

    [SerializeField] private ProjectileStatData _data;
    [SerializeField] private Rigidbody _rigidbody;

    private float _elapsed;
    
    public void Initialize(IAttacker owner)
    {
        _owner = owner;
        // _target = owner.Target.TargetPoint;
    }

    public void Shoot()
    {
        Vector3 dir = (_target.position - transform.position).normalized;
        _rigidbody.linearVelocity = dir * _data.projectileSpeed;
        gameObject.SetActive(true);
    }

    private void OnEnable()
    {
        _elapsed = 0;
    }

    private void FixedUpdate()
    {
        _elapsed += Time.fixedDeltaTime;
        if (_elapsed > _data.lifecycle)
        {
            Destroy();
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out ITargetable targetable))
        {
            if (targetable == _owner.Target)
            {
                targetable.TakeDamage(_owner);
            }
            //Remove
            Destroy();
        }
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }
}