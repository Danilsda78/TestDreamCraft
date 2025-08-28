using UnityEngine;

public class MouseSetPositionSystem : ISystemOnUpdate
{
    private EntityManager _entityManager;

    public MouseSetPositionSystem(EntityManager entityManager)
    {
        _entityManager = entityManager;
    }

    public void Update()
    {
        var entities = _entityManager.GetEntitiesWithComponents(typeof(MouseControlled), typeof(GameObjectRef));

        foreach (var entityId in entities)
        {
            var mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0;
            var go = _entityManager.GetComponent<GameObjectRef>(entityId);

            go.Value.transform.position = mousePosition;
        }

    }
}