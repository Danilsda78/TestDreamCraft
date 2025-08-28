using UnityEngine;

public struct Direction : IComponent
{
    public Vector3 Value;
    public float Speed;

    public Direction(Vector3 direction, float speed = 1f)
    {
        Value = direction.normalized;
        Speed = speed;
    }
}