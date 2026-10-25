using UnityEngine;

public interface IMovementSystem
{
    public Vector2 CurrentVelocity{get; }
    void Move();
}