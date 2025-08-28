using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnEnemySystem : ISystemOnUpdate, ISystemOnStart
{
    private EntityManager _entityManager;
    private Camera _mainCamera;
    private float _spawnOffset = .5f;
    private float _spawnInterval = 1f;
    private float _spawnIntervalDelta = 0;
    private GameObjectPool<EnemyView> _enemyViewPool;
    private int _targetId;

    public SpawnEnemySystem(EntityManager entityManager, EnemyView enemyPrefab)
    {
        _entityManager = entityManager;
        _enemyViewPool = new(enemyPrefab.gameObject);
    }

    public void Start()
    {
        _mainCamera = Camera.main;
        var entities = _entityManager.GetEntitiesWithComponents(typeof(Player));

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

    private void Spawn()
    {
        var go = GameObjectPool<EnemyView>.Instance.GetObj();
        go.transform.position = GetRandomSpawnPosition();

        var e = Entity.Create();
        _entityManager.AddComponent(e.Id, new Enemy(go));
        _entityManager.AddComponent(e.Id, new GameObjectRef(go.gameObject));
        _entityManager.AddComponent(e.Id, new Target(_targetId));
    }
}
