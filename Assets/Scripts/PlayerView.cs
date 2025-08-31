using UnityEngine;
using UnityEngine.UI;

public class PlayerView : MonoBehaviour, IDamageble
{
    [SerializeField] public Slider _hpBar;

    public float Speed = 1f;
    public float MaxHealth = 1;
    public int EntityId { get; set; }

    public void OnReloudHpBar(float newValue)
    {
        _hpBar.maxValue = MaxHealth;
        _hpBar.value = newValue;
    }
}
