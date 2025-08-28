public struct Bullet : IComponent
{
    public BulletView BulletView;

    public Bullet(BulletView bulletView)
    {
        BulletView = bulletView;
        BulletView.CurrentLifetime = BulletView.Lifetime;
    }
};