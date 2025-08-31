using System.Collections.Generic;

public class SystemManager
{
    private List<ISystemOnStart> _systemsOnStart;
    private List<ISystemOnUpdate> _systemsOnUpdate;
    private List<ISystemOnFixedUpdate> _systemsOnFixedUpdate;
    private List<ISystem> _systems;
    private EntityManager _entityManager;

    public SystemManager(EntityManager entityManager)
    {
        _systemsOnStart = new List<ISystemOnStart>();
        _systemsOnUpdate = new List<ISystemOnUpdate>();
        _systemsOnFixedUpdate = new List<ISystemOnFixedUpdate>();
        _systems = new List<ISystem>();

        _entityManager = entityManager;
    }

    public void AddSystem(ISystem system)
    {
        system.EntityManager = _entityManager;
        _systems.Add(system);

        if (system is ISystemOnStart)
            _systemsOnStart.Add((ISystemOnStart)system);

        if (system is ISystemOnUpdate)
            _systemsOnUpdate.Add((ISystemOnUpdate)system);

        if (system is ISystemOnFixedUpdate)
            _systemsOnFixedUpdate.Add((ISystemOnFixedUpdate)system);
    }

    public void Start()
    {
        foreach (var system in _systemsOnStart)
            system.Start();
    }

    public void Update()
    {
        foreach (var system in _systemsOnUpdate)
            system.Update();
    }

    public void FixedUpdate()
    {
        foreach (var system in _systemsOnFixedUpdate)
            system.FixedUpdate();
    }

    public EntityManager GetEntityManager()
    {
        return _entityManager;
    }
}