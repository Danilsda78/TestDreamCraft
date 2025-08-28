using UnityEngine;

public class BulletView : MonoBehaviour
{
    public float Speed = 10f;
    public float Lifetime = 3f;
    public float AttackSpeed = 1f;
    public float CurrentLifetime;

    private void OnTriggerEnter2D(Collider2D collision)
    {

    }
}