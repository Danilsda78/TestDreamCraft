using UnityEngine;

public class MovementSystem : ISystemOnUpdate, ISystemOnFixedUpdate
{
    private EntityManager _entityManager;

    public MovementSystem(EntityManager entityManager)
    {
        _entityManager = entityManager;
    }


    public void Update()
    {
        ProcessDirectionMovement();
    }

    public void FixedUpdate()
    {
        ProcessVelocityMovement();
    }

    private void ProcessDirectionMovement()
    {
        var entities = _entityManager.GetEntitiesWithComponents(typeof(Direction), typeof(MoveDirection), typeof(GameObjectRef));
        foreach (var entityId in entities)
        {
            var go = _entityManager.GetComponent<GameObjectRef>(entityId).Value;
            var direction = _entityManager.GetComponent<Direction>(entityId);

            go.transform.position += direction.Value * direction.Speed * Time.deltaTime;
        }
    }

    private void ProcessVelocityMovement()
    {
        var entities = _entityManager.GetEntitiesWithComponents(typeof(Direction), typeof(MoveVelocity), typeof(GameObjectRef));

        foreach (var entityId in entities)
        {
            var direction = _entityManager.GetComponent<Direction>(entityId);
            var go = _entityManager.GetComponent<GameObjectRef>(entityId).Value;
            var rb = go.GetComponent<Rigidbody2D>();

            rb.MovePosition(rb.position + (Vector2)(direction.Value * direction.Speed * Time.fixedDeltaTime));
        }
    }
}