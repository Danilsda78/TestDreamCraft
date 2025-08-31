using System.Collections;
using UnityEngine;

public class WeaponAutomat : IWeapon
{
    private EntityManager _entityManager;
    private GameObjectPool<BulletView> _bulletPool;
    private float _nextFireTime;

    public WeaponAutomat(EntityManager entityManager, GameObject bulletPrefab)
    {
        _entityManager = entityManager;
        _bulletPool = new(bulletPrefab);
    }

    public void Shoot()
    {
        if (Time.time < _nextFireTime)
            return;

        CoroutineRunner.StartCoroutine(ShootQueue());
    }

    private IEnumerator ShootQueue()
    {
        var player = _entityManager.GetComponent<Player>(GetIdPlayer()).PlayerView;

        for (int i = 0; i < 3; i++)
        {
            var e = Entity.Create();
            var bullet = _bulletPool.GetObj();

            bullet.transform.position = player.transform.position;
            _nextFireTime = Time.time + 1f / bullet.AttackSpeed;
            bullet.EntityId = e.Id;
            bullet.ETrigger += CreateEntityDamageble;

            _entityManager.AddComponent(e.Id, new Bullet(bullet, _bulletPool));
            _entityManager.AddComponent(e.Id, new GameObjectRef(bullet.gameObject));
            _entityManager.AddComponent(e.Id, new Direction(GetDirection(player.transform.rotation), bullet.Speed));
            _entityManager.AddComponent(e.Id, new MoveDirection());

            CoroutineRunner.StartCoroutine(LifeBullet(bullet));
            yield return new WaitForSeconds(0.1f);
        }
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

    private IEnumerator LifeBullet(BulletView bullet)
    {
        yield return new WaitForSeconds(bullet.Lifetime);
        DestroyBullet(bullet);
    }

    private void CreateEntityDamageble(BulletView bullet, int idTarget)
    {
        if (idTarget == GetIdPlayer())
            return;

        var e = Entity.Create();
        
        _entityManager.AddComponent(e.Id, new Damage(idTarget, bullet.Damage, bullet.EntityId));
        DestroyBullet(bullet);
    }

    private void DestroyBullet(BulletView bullet)
    {
        _bulletPool.ReturnObj(bullet);
        _entityManager.RemoveEntity(bullet.EntityId);
    }
}
