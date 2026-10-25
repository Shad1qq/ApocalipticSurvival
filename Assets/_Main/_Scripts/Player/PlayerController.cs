using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]private MovementData _data;

    private MovementSystem _movementSystem;
    private PlayerBrain _brain;


    private void Start()
    {
        _brain = GetComponent<PlayerBrain>();

        _movementSystem = new MovementSystem(_data, _brain);
    }

    private void FixedUpdate()
    {
        _movementSystem.Move();
    }
}
