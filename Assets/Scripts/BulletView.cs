using UnityEngine;

public class BulletView : MonoBehaviour
{
    public float Speed = 10f;
    public float Lifetime = 3f;
    public float CurrentLifetime;
    //public Action<BulletView> BulletViewAction;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(1);

    }
}