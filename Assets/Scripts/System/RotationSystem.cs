using UnityEngine;

public class RotationSystem : ISystemOnUpdate
{
    private EntityManager _entityManager;

    public RotationSystem(EntityManager entityManager)
    {
        _entityManager = entityManager;
    }

    public void Update()
    {
        SetRotation();
    }

    private void SetRotation()
    {
        var entities = _entityManager.GetEntitiesWithComponents(typeof(GameObjectRef), typeof(Target));

        foreach (var entityId in entities)
        {
            var go = _entityManager.GetComponent<GameObjectRef>(entityId).Value;
            var targetId = _entityManager.GetComponent<Target>(entityId).EntityId;
            var targetPosition = _entityManager.GetComponent<GameObjectRef>(targetId).Value.transform.position;

            go.transform.rotation = GetAngleToTarget(go.transform.position, targetPosition);
        }
    }

    private Quaternion GetAngleToTarget(Vector3 position, Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - position;
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        return Quaternion.AngleAxis(-angle, Vector3.forward);
    }
}
