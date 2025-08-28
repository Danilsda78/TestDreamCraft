using UnityEngine;
using UnityEngine.EventSystems;

public class ShootSystem : ISystemOnUpdate
{
    private EntityManager _entityManager;
    private GameObjectPool<BulletView> _bulletPool;

    public ShootSystem(EntityManager entityManager, GameObject bulletPrefab1, GameObject bulletPrefabQueue)
    {
        _entityManager = entityManager;
        _bulletPool = new(bulletPrefab1);
    }

    public void Update()
    {
        if (Input.GetMouseButton(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            var weapon = _entityManager.GetComponent<Weapon>(GetIdPlayer()).Value;
            weapon.Shoot();
        }

        LifeBullet();
    }

    private int GetIdPlayer()
    {
        var ePlayers = _entityManager.GetEntitiesWithComponents(typeof(Player));
        int id = 0;

        foreach (var ePlayer in ePlayers)
            id = ePlayer;

        return id;
    }

    private void LifeBullet()
    {
        var eBullets = _entityManager.GetEntitiesWithComponents(typeof(Bullet));
        foreach (var eBulletId in eBullets)
        {
            var c = _entityManager.GetComponent<Bullet>(eBulletId);
            c.BulletView.CurrentLifetime -= Time.deltaTime;

            if (c.BulletView.CurrentLifetime <= 0)
            {
                DestroyBullet(ref c, eBulletId);
                return;
            }
        }
    }

    private void DestroyBullet(ref Bullet c, int eId)
    {
        _bulletPool.ReturnObj(c.BulletView);
        _entityManager.RemoveEntity(eId);
    }
}