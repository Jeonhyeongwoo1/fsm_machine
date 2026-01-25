using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform _followTarget;
    [SerializeField] private InputActionSO _inputActionSO;

    [SerializeField] private float _sensitivity = 0.3f;
    [SerializeField] private Vector2 _pitchLimit = new Vector2(-30, 60);
    
    private float _yaw;
    private float _pitch;
    private float _distance = 10f;

    private void Awake()
    {
        _yaw = _followTarget.eulerAngles.y;
        _pitch = 20f;
        _distance = 20f;
    }

    private void OnEnable()
    {
        _inputActionSO.DragEvent += OnCameraDrag;
        _inputActionSO.ZoomEvent += OnZoom;
    }

    private void OnDisable()
    {
        _inputActionSO.DragEvent -= OnCameraDrag;
        _inputActionSO.ZoomEvent -= OnZoom;
    }
    
    private void OnZoom(float zoomValue)
    {
        _distance = Mathf.Max(8, _distance + zoomValue);
    }

    private void OnCameraDrag(Vector2 delta)
    {
        _yaw += delta.x * _sensitivity;
        _pitch -= delta.y * _sensitivity;
        _pitch = Mathf.Clamp(_pitch, _pitchLimit.x, _pitchLimit.y);
    }

    private void LateUpdate()
    {
        var followTargetPosition = _followTarget.position + new Vector3(0, 1f, 0);
        var targetRotation = Quaternion.Euler(_pitch, _yaw, 0);
        var targetPosition = followTargetPosition - (targetRotation * Vector3.forward * _distance);

        transform.position = targetPosition;
        transform.rotation = targetRotation;
    }
}