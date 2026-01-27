using TMPro.EditorUtilities;
using UnityEngine;

public interface IMovable
{
    public Vector2 MovementDirection { get; set; }
    public Rigidbody Rigidbody { get; }
    public MovementData MovementData { get; }
    public PlayerMovement Movement { get; }
    public Animator Animator { get; }
}