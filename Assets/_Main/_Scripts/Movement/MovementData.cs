using System;
using UnityEngine;

[Serializable]
public class MovementData
{
    [field: SerializeField]public int Speed {get; private set;}
    [field: SerializeField]public AudioData AudioStep{get; private set;}
    public Rigidbody Rigidbody;
}
