
public struct Damage : IComponent
{
    public int TargetId;
    public float Value;
    public int DamageDealerEntityId;

    public Damage(int targetId, float value, int DealerId)
    {
        TargetId = targetId;
        Value = value;
        DamageDealerEntityId = DealerId;
    }
}