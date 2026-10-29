using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public MovementData Data;

    private MovementSystem _movementSystem;
    private PlayerBrain _brain;


    private void Start()
    {
        _brain = GetComponent<PlayerBrain>();

        _movementSystem = new MovementSystem(Data, _brain);    
    }

    private void FixedUpdate()
    {
        _movementSystem.Move();
    }
}
