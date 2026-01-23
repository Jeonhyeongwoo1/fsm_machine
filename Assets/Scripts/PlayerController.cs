using System;
using UnityEngine;

public class PlayerController : MonoBehaviour, ITargetable
{
    public bool IsDead => _isDead;
    public Vector3 Position => _rigidbody?.position ?? transform.position;

    private Animator _animator;
    private InputSystem_Actions _inputAction;
    private Rigidbody _rigidbody;

    private float _moveSpeed = 5f;
    private bool _isDead;
    private float _currentHP;
    
    [SerializeField] private CombatStatSO _combatStatData;
    
    private readonly int IsMoving = Animator.StringToHash("IsMoving");
    private readonly int Dead = Animator.StringToHash("Dead");
    
    private void Awake()
    {
        TryGetComponent(out _rigidbody);
        TryGetComponent(out _animator);
        _inputAction = new InputSystem_Actions();
        _currentHP = _combatStatData.MaxHp;
    }

    private void OnEnable()
    {
        _inputAction.Enable();
    }

    private void OnDisable()
    {
        _inputAction.Disable();
    }

    public void TakeDamage(IAttacker attacker)
    {
        float damage = attacker.Data.Damage;
        _currentHP = Mathf.Max(0, _currentHP - damage);
        if (_currentHP == 0)
        {
            _isDead = true;
            _animator.SetTrigger(Dead);
        }
    }

    private void FixedUpdate()
    {
        if (_inputAction == null || IsDead)
        {
            return;
        }

        var inputValue = _inputAction.Player.Move.ReadValue<Vector2>();
        bool isMoving = inputValue != Vector2.zero;
        _animator.SetBool(IsMoving, isMoving);

        if (isMoving)
        {
            // 캐릭터 애니메이션이 이미 앞으로 움직이는 애니메이션
            // Vector3 moveDirection = _rigidbody.position + new Vector3(inputValue.x, 0, inputValue.y) * (Time.fixedDeltaTime * _moveSpeed);
            // _rigidbody.MovePosition(moveDirection);

            Vector3 targetDirection = new Vector3(inputValue.x, 0f, inputValue.y);
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            Quaternion rotation = Quaternion.Slerp(_rigidbody.rotation, targetRotation, 30 * Time.fixedDeltaTime);
            _rigidbody.MoveRotation(rotation);
        }
    }
}