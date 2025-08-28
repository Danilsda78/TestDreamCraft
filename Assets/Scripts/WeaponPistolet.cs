using UnityEngine;

public class WeaponPistolet : IWeapon
{
    private EntityManager _entityManager;
    private GameObjectPool<BulletView> _bulletPool;
    private float _nextFireTime;

    public WeaponPistolet(EntityManager entityManager, GameObject bulletPrefab)
    {
        _entityManager = entityManager;
        _bulletPool = new(bulletPrefab);
    }

    public void Shoot()
    {
        if (Time.time < _nextFireTime)
            return;

        var cPlayer = _entityManager.GetComponent<Player>(GetIdPlayer());
        var go = _bulletPool.GetObj();
        go.transform.position = cPlayer.PlayerView.transform.position;

        var e = Entity.Create();
        _entityManager.AddComponent(e.Id, new Bullet(go));
        _entityManager.AddComponent(e.Id, new GameObjectRef(go.gameObject));
        _entityManager.AddComponent(e.Id, new Direction(GetDirection(cPlayer.PlayerView.transform.rotation), go.Speed));
        _entityManager.AddComponent(e.Id, new MoveDirection());

        _nextFireTime = Time.time + 1f / go.AttackSpeed;
    }

    private Vector3 GetDirection(Quaternion rotation)
    {
        float angleZ = rotation.eulerAngles.z;
        float angleRad = (angleZ + 90f) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }

    private int GetIdPlayer()
    {
        var ePlayers = _entityManager.GetEntitiesWithComponents(typeof(Player));
        int id = 0;

        foreach (var ePlayer in ePlayers)
            id = ePlayer;

        return id;
    }
}
