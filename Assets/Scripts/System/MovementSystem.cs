using UnityEngine;

public class MovementSystem : BaseSystem, ISystemOnUpdate, ISystemOnFixedUpdate
{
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
        var entities = EntityManager.GetEntitiesWithComponents(typeof(Direction), typeof(MoveDirection), typeof(GameObjectRef));
        foreach (var entityId in entities)
        {
            var go = EntityManager.GetComponent<GameObjectRef>(entityId).Value;
            var direction = EntityManager.GetComponent<Direction>(entityId);

            go.transform.position += direction.Value * direction.Speed * Time.deltaTime;
        }
    }

    private void ProcessVelocityMovement()
    {
        var entities = EntityManager.GetEntitiesWithComponents(typeof(Direction), typeof(MoveVelocity), typeof(GameObjectRef));

        foreach (var entityId in entities)
        {
            var direction = EntityManager.GetComponent<Direction>(entityId);
            var go = EntityManager.GetComponent<GameObjectRef>(entityId).Value;
            var rb = go.GetComponent<Rigidbody2D>();

            rb.MovePosition(rb.position + (Vector2)(direction.Value * direction.Speed * Time.fixedDeltaTime));
        }
    }
}