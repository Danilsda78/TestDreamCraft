using UnityEngine;

public class InputDirectionSystem : BaseSystem, ISystemOnUpdate
{

    public void Update()
    {
        Vector3 inputDirection = GetInputDirection();

        var entities = EntityManager.GetEntitiesWithComponents(typeof(Player));

        foreach (var entityId in entities)
        {
            var speed = EntityManager.GetComponent<Player>(entityId).PlayerView.Speed;

            if (inputDirection != Vector3.zero)
                EntityManager.AddComponent(entityId, new Direction(inputDirection, speed));
            else if (EntityManager.HasComponent<Direction>(entityId))
                EntityManager.RemoveComponent<Direction>(entityId);
        }
    }

    private Vector3 GetInputDirection()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        return new Vector3(horizontal, vertical, 0).normalized;
    }
}