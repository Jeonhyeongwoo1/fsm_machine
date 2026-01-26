using UnityEngine;

public interface IEntity
{
    public Animator Animator { get; }
    public Transform Transform { get; }
}