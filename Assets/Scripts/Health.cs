using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event Action<float> OnTakeDamage;
    public event Action OnDie;
    
    private float _maxHP;
    private float _currentHP;

    public void Initialize(float maxHp)
    {
        _maxHP = _currentHP = maxHp;
    }

    public void TakeDamage(float damage)
    {
        _currentHP = Mathf.Max(0, _currentHP - damage);
        OnTakeDamage?.Invoke(_currentHP);
        if (_currentHP == 0)
        {
            OnDie?.Invoke();
        }
    }
}