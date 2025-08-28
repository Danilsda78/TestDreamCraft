using UnityEngine;

public class GameECSController : ECSController
{
    [SerializeField] private PlayerView _playerPrefab;
    [SerializeField] private EnemyView _enemyPrefab;
    [SerializeField] private GameObject _mousePrefab;
    [SerializeField] private GameObject _bulletPrefab;

    private int _mouseEntityId;


    protected override void InitializeSystems()
    {
        _systemManager.AddSystem(new InputDirectionSystem(_entityManager));
        _systemManager.AddSystem(new MovementSystem(_entityManager));
        _systemManager.AddSystem(new MouseSetPositionSystem(_entityManager));
        _systemManager.AddSystem(new RotationSystem(_entityManager));
        _systemManager.AddSystem(new ShootSystem(_entityManager, _bulletPrefab, _bulletPrefab));
        _systemManager.AddSystem(new SpawnEnemySystem(_entityManager, _enemyPrefab));
        _systemManager.AddSystem(new EnemyFollowSystem(_entityManager));
    }

    protected override void InitializeEntities()
    {
        _mouseEntityId = CreateMouse();
        CreatePlayer(_mouseEntityId);
    }

    private int CreateMouse()
    {
        var entity = Entity.Create();
        var go = Instantiate(_mousePrefab);

        _entityManager.AddComponent(entity.Id, new GameObjectRef(go));
        _entityManager.AddComponent(entity.Id, new MouseControlled());
        _entityManager.AddComponent(entity.Id, new MoveDirection());

        return entity.Id;
    }

    private int CreatePlayer(int targetId)
    {
        var entity = Entity.Create();
        var go = Instantiate(_playerPrefab);

        _entityManager.AddComponent(entity.Id, new Player(go));
        _entityManager.AddComponent(entity.Id, new GameObjectRef(go.gameObject));
        _entityManager.AddComponent(entity.Id, new MoveVelocity());
        _entityManager.AddComponent(entity.Id, new Target(targetId));

        return entity.Id;
    }
}
