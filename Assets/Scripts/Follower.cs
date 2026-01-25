using System;
using UnityEngine;

public class Follower : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _offset;

    private void Update()
    {
        if (_target == null)
        {
            return;
        }

        Vector3 myPos = transform.position;
        transform.position = Vector3.Lerp(myPos, _target.position + _offset, Time.deltaTime * 10);
    }
}