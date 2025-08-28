using UnityEngine;

public class ShootSystem : ISystemOnUpdate
{
    private EntityManager _entityManager;
    private GameObjectPool<BulletView> _bulletPool;
    public ShootSystem(EntityManager entityManager, GameObject bulletPrefab1, GameObject bulletPrefab2)
    {
        _entityManager = entityManager;
        _bulletPool = new(bulletPrefab1);
    }

    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var ePlayers = _entityManager.GetEntitiesWithComponents(typeof(Player));
            int ePlayerId = -1;

            foreach (var ePlayer in ePlayers)
                ePlayerId = ePlayer;

            if (ePlayerId < 0)
                return;

            var cPlayer = _entityManager.GetComponent<Player>(ePlayerId);
            var go = GameObjectPool<BulletView>.Instance.GetObj();
            go.transform.position = cPlayer.PlayerView.transform.position;

            var e = Entity.Create();
            _entityManager.AddComponent(e.Id, new Bullet(go));
            _entityManager.AddComponent(e.Id, new GameObjectRef(go.gameObject));
            _entityManager.AddComponent(e.Id, new Direction(GetDirectionFromQuaternion(cPlayer.PlayerView.transform.rotation), go.Speed));
            _entityManager.AddComponent(e.Id, new MoveDirection());
        }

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

    private Vector2 GetDirectionFromQuaternion(Quaternion rotation)
    {
        float angleZ = rotation.eulerAngles.z;
        float angleRad = (angleZ + 90f) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }

    private void DestroyBullet(ref Bullet c, int eId)
    {
        GameObjectPool<BulletView>.Instance.ReturnObj(c.BulletView);
        _entityManager.RemoveEntity(eId);
    }
}