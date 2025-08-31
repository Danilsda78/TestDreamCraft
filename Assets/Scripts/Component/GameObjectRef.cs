using System;
using UnityEngine;

public struct GameObjectRef : IComponent
{
    public GameObject Value;
    public Action<int> EDestroy;

    public GameObjectRef(GameObject gameObject, Action<int> eDestroy = default)
    {
        Value = gameObject;
        EDestroy = eDestroy;
    }
}