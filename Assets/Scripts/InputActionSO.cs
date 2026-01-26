using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputAction", menuName = "Data/InputAction")]
public class InputActionSO : ScriptableObject, InputSystem_Actions.IPlayerActions
{
    public event Action<Vector2> MoveEvent;
    public event Action<Vector2> DragEvent;
    public event Action<float> ZoomEvent;
    public event Action AttackEvent;
    
    private InputSystem_Actions _inputAction;

    private void OnEnable()
    {
        if (_inputAction == null)
        {
            _inputAction = new InputSystem_Actions();
            _inputAction.Player.SetCallbacks(this);
        }
        
        _inputAction.Enable();
    }

    private void OnDisable()
    {
        _inputAction?.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnDrag(InputAction.CallbackContext context)
    {
        DragEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnZoom(InputAction.CallbackContext context)
    {
        ZoomEvent?.Invoke(context.ReadValue<float>());
    }
    
    public void OnAttack(InputAction.CallbackContext context)
    {
        AttackEvent?.Invoke();
    }

    #region NotUseCallback

    public void OnLook(InputAction.CallbackContext context)
    {
    }


    public void OnInteract(InputAction.CallbackContext context)
    {
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
    }

    public void OnJump(InputAction.CallbackContext context)
    {
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
    }

    public void OnNext(InputAction.CallbackContext context)
    {
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
    }

    
    #endregion
}