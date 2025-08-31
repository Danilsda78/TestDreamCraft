using System;

public struct Health : IComponent
{
    private float _value;
    
    public Action<float> EChange;
    public float Value
    {
        get => _value;
        set
        {
            EChange?.Invoke(value);
            _value = value;
        }
    }

    public Health(float value, Action<float> eChange = default)
    {
        EChange = eChange;
        _value = value;
        EChange?.Invoke(value);
    }
}