using UnityEngine;

public class RotationSystem : BaseSystem, ISystemOnUpdate
{
    public void Update()
    {
        SetRotation();
    }

    private void SetRotation()
    {
        var entities = EntityManager.GetEntitiesWithComponents(typeof(GameObjectRef), typeof(Target));

        foreach (var entityId in entities)
        {
            var go = EntityManager.GetComponent<GameObjectRef>(entityId).Value;
            var targetId = EntityManager.GetComponent<Target>(entityId).EntityId;
            var targetPosition = EntityManager.GetComponent<GameObjectRef>(targetId).Value.transform.position;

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
