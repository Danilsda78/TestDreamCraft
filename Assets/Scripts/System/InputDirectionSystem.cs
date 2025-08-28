using UnityEngine;

public class InputDirectionSystem : ISystemOnUpdate
{
    private EntityManager _entityManager;

    public InputDirectionSystem(EntityManager entityManager)
    {
        _entityManager = entityManager;
    }


    public void Update()
    {
        Vector3 inputDirection = GetInputDirection();

        var entities = _entityManager.GetEntitiesWithComponents(typeof(Player));

        foreach (var entityId in entities)
        {
            var speed = _entityManager.GetComponent<Player>(entityId).PlayerView.Speed;

            if (inputDirection != Vector3.zero)
                _entityManager.AddComponent(entityId, new Direction(inputDirection, speed));
            else if (_entityManager.HasComponent<Direction>(entityId))
                _entityManager.RemoveComponent<Direction>(entityId);
        }
    }

    private Vector3 GetInputDirection()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        return new Vector3(horizontal, vertical, 0).normalized;
    }
}