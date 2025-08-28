public struct Weapon : IComponent
{
    public IWeapon Value;

    public Weapon(IWeapon value)
    {
        Value = value;
    }
}