using System;
using System.Collections.Generic;

public class EntityManager
{
    private Dictionary<Type, Dictionary<int, IComponent>> _componentStores;
    private Dictionary<int, HashSet<Type>> _entityComponents;

    public EntityManager()
    {
        _componentStores = new Dictionary<Type, Dictionary<int, IComponent>>();
        _entityComponents = new Dictionary<int, HashSet<Type>>();
    }

    public T AddComponent<T>(int entityId, T component) where T : IComponent
    {
        var type = typeof(T);

        if (!_componentStores.ContainsKey(type))
            _componentStores[type] = new Dictionary<int, IComponent>();

        _componentStores[type][entityId] = component;

        if (!_entityComponents.ContainsKey(entityId))
            _entityComponents[entityId] = new HashSet<Type>();

        _entityComponents[entityId].Add(type);
        return component;
    }

    public bool RemoveComponent<T>(int entityId) where T : IComponent
    {
        var type = typeof(T);

        if (_componentStores.ContainsKey(type) && _componentStores[type].ContainsKey(entityId))
            _componentStores[type].Remove(entityId);

        if (_entityComponents.ContainsKey(entityId) && _entityComponents[entityId].Contains(type))
        {
            _entityComponents[entityId].Remove(type);

            if (_entityComponents[entityId].Count == 0)
                _entityComponents.Remove(entityId);

            return true;
        }

        return false;
    }

    public T GetComponent<T>(int entityId) where T : IComponent
    {
        var type = typeof(T);

        if (_componentStores.ContainsKey(type) && _componentStores[type].ContainsKey(entityId))
            return (T)_componentStores[type][entityId];

        return default(T);
    }

    public bool HasComponent<T>(int entityId) where T : IComponent
    {
        var type = typeof(T);
        return _entityComponents.ContainsKey(entityId) && _entityComponents[entityId].Contains(type);
    }

    public IEnumerable<int> GetEntitiesWithComponents(params Type[] componentTypes)
    {
        foreach (var entityId in _entityComponents.Keys)
        {
            bool hasAllComponents = true;

            foreach (var type in componentTypes)
            {
                if (!_entityComponents[entityId].Contains(type))
                {
                    hasAllComponents = false;
                    break;
                }
            }

            if (hasAllComponents)
                yield return entityId;
        }
    }

    public void RemoveEntity(int entityId)
    {
        if (_entityComponents.ContainsKey(entityId))
        {
            foreach (var componentType in _entityComponents[entityId])
                if (_componentStores.ContainsKey(componentType))
                    _componentStores[componentType].Remove(entityId);

            _entityComponents.Remove(entityId);
        }
    }
}