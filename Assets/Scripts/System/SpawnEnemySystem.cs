using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnEnemySystem : BaseSystem, ISystemOnUpdate, ISystemOnStart
{
    private Camera _mainCamera;
    private float _spawnOffset = .5f;
    private float _spawnInterval = 1f;
    private float _spawnIntervalDelta = 0;
    private List<GameObjectPool<EnemyView>> _poolList = new();
    private Dictionary<int, GameObjectPool<EnemyView>> _idPoolDictionary = new();
    private int _targetId;

    public SpawnEnemySystem(List<EnemyView> enemyPrefabList)
    {
        foreach (var enemyView in enemyPrefabList)
            _poolList.Add(new GameObjectPool<EnemyView>(enemyView.gameObject));
    }

    public void Start()
    {
        _mainCamera = Camera.main;
        var entities = EntityManager.GetEntitiesWithComponents(typeof(Player));

        foreach (var entity in entities)
            _targetId = entity;
    }

    public void Update()
    {
        if (_spawnIntervalDelta <= 0)
        {
            _spawnIntervalDelta = _spawnInterval;
            Spawn();
        }

        _spawnIntervalDelta -= Time.deltaTime;
    }

    private void Spawn()
    {
        var entityes = EntityManager.GetEntitiesWithComponents(typeof(Player));
        var isStop = true;

        foreach (var entity in entityes)
            isStop = false;

        if (isStop)
            return;

        CreateEnemy();
    }

    private void CreateEnemy()
    {
        var rnd = Random.Range(0, _poolList.Count);

        var e = Entity.Create();
        var enemy = _poolList[rnd].GetObj();
        enemy.transform.position = GetRandomSpawnPosition();
        enemy.EntityId = e.Id;
        enemy.ETrigger += CreateEntityDamageble;

        EntityManager.AddComponent(e.Id, new Enemy(enemy));
        EntityManager.AddComponent(e.Id, new GameObjectRef(enemy.gameObject, OnDestroy));
        EntityManager.AddComponent(e.Id, new Health(enemy.MaxHealth, enemy.OnReloudHpBar));

        SetTarget(e.Id);

        _idPoolDictionary.Add(e.Id, _poolList[rnd]);
    }

    private void CreateEntityDamageble(EnemyView enemy, int targetId)
    {
        if (targetId != _targetId)
            return;

        EntityManager.AddComponent(Entity.Create().Id, new Damage(_targetId, enemy.Damage, enemy.EntityId));
    }

    private void OnDestroy(int Id)
    {
        var enemy = EntityManager.GetComponent<Enemy>(Id).EnemyView;
        _idPoolDictionary.TryGetValue(Id, out var pool);

        pool.ReturnObj(enemy);
        EntityManager.RemoveEntity(Id);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        int side = Random.Range(0, 4);
        Vector3 spawnPosition = Vector3.zero;

        float screenAspect = (float)Screen.width / Screen.height;
        float cameraHeight = _mainCamera.orthographicSize * 2;
        Bounds screenBounds = new Bounds(
            _mainCamera.transform.position,
            new Vector3(cameraHeight * screenAspect, cameraHeight, 0)
        );

        switch (side)
        {
            case 0: // Верх
                spawnPosition = new Vector3(
                    Random.Range(screenBounds.min.x, screenBounds.max.x),
                    screenBounds.max.y + _spawnOffset,
                    0
                );
                break;

            case 1: // Право
                spawnPosition = new Vector3(
                    screenBounds.max.x + _spawnOffset,
                    Random.Range(screenBounds.min.y, screenBounds.max.y),
                    0
                );
                break;

            case 2: // Низ
                spawnPosition = new Vector3(
                    Random.Range(screenBounds.min.x, screenBounds.max.x),
                    screenBounds.min.y - _spawnOffset,
                    0
                );
                break;

            case 3: // Лево
                spawnPosition = new Vector3(
                    screenBounds.min.x - _spawnOffset,
                    Random.Range(screenBounds.min.y, screenBounds.max.y),
                    0
                );
                break;
        }

        return spawnPosition;
    }

    private void SetTarget(int Id)
    {
        var entityes = EntityManager.GetEntitiesWithComponents(typeof(Player));

        foreach (var entity in entityes)
            EntityManager.AddComponent(Id, new Target(entity));
    }
}
