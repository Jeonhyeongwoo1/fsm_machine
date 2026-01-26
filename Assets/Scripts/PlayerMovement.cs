using System;
using UnityEngine;

[Serializable]
public class MovementData
{
    public float verticalVelocity;
    public float slopeMaxAngle = 40f;
    public float moveSpeed = 5f;
    public bool isMoving;
}

public class PlayerMovement : MonoBehaviour
{
    public bool IsActivate { get; private set; }
    private Rigidbody Rigidbody => _owner.Rigidbody;
    private Vector2 _currentMovementInputValue;
    private int _groundLayer;
    private IMovable _owner;
    private const float Gravity = -9.81f;

    private void Awake()
    {
        _groundLayer = 1 << LayerMask.NameToLayer("Ground");
    }

    public void Initialize(IMovable owner)
    {
        _owner = owner;
    }

    private void FixedUpdate()
    {
        if (!IsActivate)
        {
            Rigidbody.angularVelocity = Vector3.zero;
            Rigidbody.linearVelocity = Vector3.zero;
            return;
        }

        var inputValue = _currentMovementInputValue;
        var isMoving = inputValue != Vector2.zero;
        _owner.MovementData.isMoving = isMoving;

        bool isGround = CheckGround(out RaycastHit hit);
        float defaultVerticalVelocity = Gravity;
        if (isGround)
        {
            if (_owner.MovementData.verticalVelocity < 0.0f)
            {
                _owner.MovementData.verticalVelocity = defaultVerticalVelocity;
            }
        }
        else
        {
            _owner.MovementData.verticalVelocity += Gravity * Time.fixedDeltaTime;
        }

        Vector3 targetDirection = Vector3.zero;
        if (isMoving)
        {
            Vector3 inputDir = new Vector3(inputValue.x, 0, inputValue.y);
            if (inputDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(inputDir);
                Quaternion rotation = Quaternion.Slerp(Rigidbody.rotation, targetRotation, 30 * Time.fixedDeltaTime);
                Rigidbody.MoveRotation(rotation);
            }

            bool isStableGround =
                isGround && Vector3.Angle(Vector3.up, hit.normal) < _owner.MovementData.slopeMaxAngle;
            if (isStableGround)
            {
                targetDirection = Vector3.ProjectOnPlane(inputDir, hit.normal).normalized;
                targetDirection *= _owner.MovementData.moveSpeed;
            }
            else
            {
                targetDirection = inputDir * _owner.MovementData.moveSpeed;
                targetDirection.y = _owner.MovementData.verticalVelocity;
            }
        }
        else
        {
            // targetVelocity = new Vector3(0, _rigidbody.linearVelocity.y, 0);
            targetDirection = isGround ? Vector3.zero : new Vector3(0, _owner.MovementData.verticalVelocity, 0);
        }

        Rigidbody.angularVelocity = Vector3.zero;
        Rigidbody.linearVelocity = targetDirection;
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

    public void Activate(bool isActivate)
    {
        IsActivate = isActivate;
    }

    public void SetCurrentMovementInputValue(Vector2 movementValue)
    {
        _currentMovementInputValue = movementValue;
    }
}