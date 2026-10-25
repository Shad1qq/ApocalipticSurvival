using System;
using UnityEngine;
public class PlayerBrain : MonoBehaviour, IBrain
{
    public Vector3 Direction{get; private set;}

    private void Update()
    {
        Direction = InputHandler.ReadDirectionValue();
    }
}
