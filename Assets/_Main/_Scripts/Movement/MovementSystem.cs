using UnityEngine;

public class MovementSystem : IMovementSystem
{
    private MovementData _data;
    private IBrain _brain;
    public MovementSystem(MovementData data, IBrain brain)
    {
        _data = data;
        _brain = brain; 
    }

    public Vector2 CurrentVelocity => _data.Rigidbody.linearVelocity;

    public void Move()
    {
        var sDirection = _brain.Direction;

        var worldDirection = _data.Rigidbody.transform.TransformDirection(sDirection);
        Vector3 moveDirection = new Vector3(worldDirection.x, 0, worldDirection.z);

        if (moveDirection.sqrMagnitude > 0)
        {
            moveDirection.Normalize();
        }

        _data.Rigidbody.linearVelocity = new Vector3(moveDirection.x*_data.Speed, CurrentVelocity.y, moveDirection.z*_data.Speed);
    }

}
