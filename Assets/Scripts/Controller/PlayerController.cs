using System;
using UnityEngine;

public class PlayerController : CreatureController, ITargetable
{
    public delegate void OnTakeDamage(ITargetable notifer);

    public Transform Transform => transform;
    public Transform TargetPoint => _targetPoint;
    public bool IsDead => _isDead;
    public Vector3 Position => _rigidbody?.position ?? transform.position;

    private Animator _animator;
    private Rigidbody _rigidbody;

    private float _moveSpeed = 5f;
    private bool _isDead;
    private float _currentHP;

    [SerializeField] private CombatStatSO _combatStatData;
    [SerializeField] private Transform _targetPoint;
    [SerializeField] private InputActionSO _inputActionSO;

    private readonly int IsMoving = Animator.StringToHash("IsMoving");
    private readonly int Dead = Animator.StringToHash("Dead");
    private readonly float Gravity = -9.81f;
    
    private OnTakeDamage _onTakeDamage;
    private Vector2 _currentMovementInputValue;
    private int _groundLayer;
    private float _verticalVelocity;
    private float _slopeMaxAngle = 40f;

    private void Awake()
    {
        TryGetComponent(out _rigidbody);
        _animator = GetComponentInChildren<Animator>();
        _currentHP = _combatStatData.MaxHp;
        _groundLayer = 1 << LayerMask.NameToLayer("Ground");
    }

    private void OnEnable()
    {
        _inputActionSO.MoveEvent += OnMove;
    }

    private void OnDisable()
    {
        _inputActionSO.MoveEvent -= OnMove;
    }

    private void OnMove(Vector2 movementValue)
    {
        _currentMovementInputValue = movementValue;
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

        _onTakeDamage?.Invoke(this);
    }

    private void FixedUpdate()
    {
        if (IsDead)
        {
            return;
        }

        var inputValue = _currentMovementInputValue;
        var isMoving = inputValue != Vector2.zero;
        _animator.SetBool(IsMoving, isMoving);
        bool isGround = CheckGround(out RaycastHit hit);
        float defaultVerticalVelocity = Gravity;
        if (isGround)
        {
            if (_verticalVelocity < 0.0f)
            {
                _verticalVelocity = defaultVerticalVelocity;
            }
        }
        else
        {
            _verticalVelocity += Gravity * Time.fixedDeltaTime;
        }

        Vector3 targetDirection = Vector3.zero;
        if (isMoving)
        {
            Vector3 inputDir = new Vector3(inputValue.x, 0, inputValue.y);
            if (inputDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(inputDir);
                Quaternion rotation = Quaternion.Slerp(_rigidbody.rotation, targetRotation, 30 * Time.fixedDeltaTime);
                _rigidbody.MoveRotation(rotation);
            }

            bool isStableGround = isGround && Vector3.Angle(Vector3.up, hit.normal) < _slopeMaxAngle;
            if (isStableGround)
            {
                targetDirection = Vector3.ProjectOnPlane(inputDir, hit.normal).normalized;
                targetDirection *= _moveSpeed;
            }
            else
            {
                targetDirection = inputDir * _moveSpeed;
                targetDirection.y = _verticalVelocity;
            }
        }
        else
        {
            // targetVelocity = new Vector3(0, _rigidbody.linearVelocity.y, 0);
            targetDirection = isGround ? Vector3.zero : new Vector3(0, _verticalVelocity, 0);
        }

        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.linearVelocity = targetDirection;
    }

    private bool CheckGround(out RaycastHit hit)
    {
        float maxDistance = 1f;
        Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;
        Debug.DrawRay(rayOrigin, Vector3.down * maxDistance, Color.red, 0.1f, false);
        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, maxDistance, _groundLayer))
        {
            return true;
        }

        hit = new RaycastHit();
        return false;
    }
}