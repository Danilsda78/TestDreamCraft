using UnityEngine;

public struct GameObjectRef : IComponent
{
    public GameObject Value;

    public GameObjectRef(GameObject gameObject)
    {
        Value = gameObject;
    }
}