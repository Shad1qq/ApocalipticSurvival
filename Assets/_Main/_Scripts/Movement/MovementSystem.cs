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

        var worldDirection = _data.Rigidbody.transform.TransformDirection(sDirection)*_data.Speed;

        _data.Rigidbody.linearVelocity = new Vector3(worldDirection.x, CurrentVelocity.y, worldDirection.z);
    }

}
