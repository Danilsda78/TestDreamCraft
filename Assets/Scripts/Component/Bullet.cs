public struct Bullet : IComponent
{
    public BulletView BulletView;
    public GameObjectPool<BulletView> ParentPool;

    public Bullet(BulletView bulletView, GameObjectPool<BulletView> parentPool)
    {
        BulletView = bulletView;
        BulletView.CurrentLifetime = BulletView.Lifetime;
        ParentPool = parentPool;
    }
};