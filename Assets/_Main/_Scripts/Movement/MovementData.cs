using System;
using UnityEngine;

[Serializable]
public class MovementData
{
    [field: SerializeField]public int Speed {get; private set;}
    public Rigidbody Rigidbody;
}
