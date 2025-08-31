public class EnemyFollowSystem : BaseSystem, ISystemOnUpdate
{
    public void Update()
    {
        var entities = EntityManager.GetEntitiesWithComponents(typeof(Enemy), typeof(Target));

        foreach (var entityId in entities)
        {
            var go = EntityManager.GetComponent<Enemy>(entityId).EnemyView;
            var targetId = EntityManager.GetComponent<Target>(entityId).EntityId;
            var goTarget = EntityManager.GetComponent<GameObjectRef>(targetId);
            var direction = (goTarget.Value.transform.position - go.transform.position).normalized;

            EntityManager.AddComponent(entityId, new Direction(direction, go.Speed));
            EntityManager.AddComponent(entityId, new MoveVelocity());
        }
    }
}
