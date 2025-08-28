using UnityEngine;

public class ECSController : MonoBehaviour
{
    protected EntityManager _entityManager;
    protected SystemManager _systemManager;

    private void Awake()
    {
        _entityManager = new EntityManager();
        _systemManager = new SystemManager(_entityManager);

        InitializeSystems();
        InitializeEntities();
    }

    protected void Start() => _systemManager.Start();
    protected void Update() => _systemManager.Update();
    protected void FixedUpdate() => _systemManager.FixedUpdate();
    protected virtual void InitializeSystems() { }
    protected virtual void InitializeEntities() { }
    public EntityManager GetEntityManager() => _entityManager;
    public SystemManager GetSystemManager() => _systemManager;
}