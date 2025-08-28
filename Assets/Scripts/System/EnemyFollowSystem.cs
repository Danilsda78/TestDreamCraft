using System;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyFollowSystem : ISystemOnUpdate
{
    private EntityManager _entityManager;

    public EnemyFollowSystem(EntityManager entityManager)
    {
        _entityManager = entityManager;
    }


    public void Update()
    {
        var entities = _entityManager.GetEntitiesWithComponents(typeof(Enemy), typeof(Target));

        foreach (var entityId in entities)
        {
            var go = _entityManager.GetComponent<Enemy>(entityId).EnemyView;
            var targetId = _entityManager.GetComponent<Target>(entityId).EntityId;
            var goTarget = _entityManager.GetComponent<GameObjectRef>(targetId);
            var direction = (goTarget.Value.transform.position - go.transform.position).normalized;

            _entityManager.AddComponent(entityId, new Direction(direction, go.Speed));
            _entityManager.AddComponent(entityId, new MoveVelocity());
        }
    }
}
