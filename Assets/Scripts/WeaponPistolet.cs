using System.Collections;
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

        var e = Entity.Create();
        var cPlayer = _entityManager.GetComponent<Player>(GetIdPlayer());
        var bullet = _bulletPool.GetObj();
        bullet.transform.position = cPlayer.PlayerView.transform.position;
        bullet.EntityId = e.Id;
        bullet.ETrigger += CreateEntityDamageble;

        _entityManager.AddComponent(e.Id, new Bullet(bullet, _bulletPool));
        _entityManager.AddComponent(e.Id, new GameObjectRef(bullet.gameObject));
        _entityManager.AddComponent(e.Id, new Direction(GetDirection(cPlayer.PlayerView.transform.rotation), bullet.Speed));
        _entityManager.AddComponent(e.Id, new MoveDirection());

        _nextFireTime = Time.time + 1f / bullet.AttackSpeed;
        CoroutineRunner.StartCoroutine(LifeBullet(bullet));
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

    private void CreateEntityDamageble(BulletView bullet, int idDamageble)
    {
        if (idDamageble == GetIdPlayer())
            return;

        var e = Entity.Create();

        _entityManager.AddComponent(e.Id, new Damage(idDamageble, bullet.Damage, bullet.EntityId));
        DestroyBullet(bullet);
    }

    private IEnumerator LifeBullet(BulletView bullet)
    {
        yield return new WaitForSeconds(bullet.Lifetime);
        DestroyBullet(bullet);
    }

    private void DestroyBullet(BulletView bullet)
    {
        _bulletPool.ReturnObj(bullet);
        _entityManager.RemoveEntity(bullet.EntityId);
    }
}
