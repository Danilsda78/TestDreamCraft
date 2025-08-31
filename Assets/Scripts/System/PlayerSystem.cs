using System.Collections.Generic;
using UnityEngine;

public class PlayerSystem : BaseSystem, ISystemOnStart
{
    private PlayerView _playerPrefab;
    private GameObject _mousePrefab;

    public PlayerSystem(PlayerView playerPrefab, GameObject mousePrefab)
    {
        _playerPrefab = playerPrefab;
        _mousePrefab = mousePrefab;
    }

    public void Start()
    {
        var targetId = CreateMouse();
        CreatePlayer(targetId);
    }

    private int CreateMouse()
    {
        var entity = Entity.Create();
        var go = GameObject.Instantiate(_mousePrefab);

        EntityManager.AddComponent(entity.Id, new GameObjectRef(go));
        EntityManager.AddComponent(entity.Id, new MouseControlled());
        EntityManager.AddComponent(entity.Id, new MoveDirection());

        return entity.Id;
    }

    private int CreatePlayer(int targetId)
    {
        var entity = Entity.Create();
        var go = GameObject.Instantiate(_playerPrefab);
        go.EntityId = entity.Id;

        EntityManager.AddComponent(entity.Id, new Player(go));
        EntityManager.AddComponent(entity.Id, new GameObjectRef(go.gameObject, OnDestroyPlayer));
        EntityManager.AddComponent(entity.Id, new MoveVelocity());
        EntityManager.AddComponent(entity.Id, new Health(go.MaxHealth, go.OnReloudHpBar));
        EntityManager.AddComponent(entity.Id, new Target(targetId));

        return entity.Id;
    }

    private void OnDestroyPlayer(int Id)
    {
        var goPlaeyr = EntityManager.GetComponent<Player>(Id).PlayerView;
        GameObject.Destroy(goPlaeyr.gameObject);
        EntityManager.RemoveEntity(Id);

        var entityes = EntityManager.GetEntitiesWithComponents(typeof(Target), typeof(Enemy));
        var listDestry = new List<int>();

        foreach (var entity in entityes)
        {
            listDestry.Add(entity);
            //var idTarget = EntityManager.GetComponent<Target>(entity).EntityId;
            //EntityManager.GetComponent<GameObjectRef>(entity).EDestroy?.Invoke(entity);
            //if (idTarget == Id)
            //    EntityManager.RemoveComponent<Target>(entity);
        }

        foreach (var entity in listDestry)
        {
            EntityManager.GetComponent<GameObjectRef>(entity).EDestroy?.Invoke(entity);

        }
    }
}
