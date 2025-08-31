using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyView : MonoBehaviour, IDamageble
{
    [SerializeField] public Slider _hpBar;

    public float Speed = 1f;
    public float MaxHealth = 1;
    public float Damage = 1f;
    public int EntityId { get; set; }
    public Action<EnemyView, int> ETrigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var demageble = collision.GetComponentInChildren<IDamageble>();

        if (demageble == null)
            return;

        ETrigger?.Invoke(this, demageble.EntityId);
    }

    public void OnReloudHpBar(float newValue)
    {
        _hpBar.maxValue = MaxHealth;
        _hpBar.value = newValue;
    }
}
