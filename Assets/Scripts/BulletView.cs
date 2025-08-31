using System;
using UnityEngine;

public class BulletView : MonoBehaviour
{
    public float Speed = 10f;
    public float Lifetime = 3f;
    public float AttackSpeed = 1f;
    public float Damage;
    public Action<BulletView, int> ETrigger;

    [HideInInspector] public float CurrentLifetime;
    [HideInInspector] public int EntityId;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var demageble = collision.GetComponentInChildren<IDamageble>();

        if (demageble == null)
            return;

        ETrigger?.Invoke(this, demageble.EntityId);
    }
}