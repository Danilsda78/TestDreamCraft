using UnityEngine;

public class MouseSetPositionSystem : BaseSystem, ISystemOnUpdate
{
    public void Update()
    {
        var entities = EntityManager.GetEntitiesWithComponents(typeof(MouseControlled), typeof(GameObjectRef));

        foreach (var entityId in entities)
        {
            var mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0;
            var go = EntityManager.GetComponent<GameObjectRef>(entityId);

            go.Value.transform.position = mousePosition;
        }

    }
}