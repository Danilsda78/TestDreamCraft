using System;
using System.Collections.Generic;

public class DamageSystem : BaseSystem, ISystemOnUpdate
{
    private List<KeyValue> _destroyList = new List<KeyValue>();
    private List<int> _removeEntity = new List<int>();

    public void Update()
    {
        var entities = EntityManager.GetEntitiesWithComponents(typeof(Damage));

        foreach (var entity in entities)
        {
            var cDamage = EntityManager.GetComponent<Damage>(entity);
            var cTargetHealth = EntityManager.GetComponent<Health>(cDamage.TargetId);
            var res = cTargetHealth.Value - cDamage.Value;
            EntityManager.AddComponent(cDamage.TargetId, new Health(res, cTargetHealth.EChange));

            if (res < 0)
            {
                var kv = new KeyValue(EntityManager.GetComponent<GameObjectRef>(cDamage.TargetId).EDestroy, cDamage.TargetId);
                _destroyList.Add(kv);
            }

            _removeEntity.Add(entity);
        }

        if (_removeEntity.Count > 0)
            foreach (var id in _removeEntity)
                EntityManager.RemoveEntity(id);

        if (_destroyList.Count > 0)
        {
            foreach (var kv in _destroyList)
                kv.Value?.Invoke(kv.Key);

            _destroyList.Clear();
        }
    }

    class KeyValue
    {
        public int Key;
        public Action<int> Value;

        public KeyValue(in Action<int> value, in int key)
        {
            Value = value;
            Key = key;
        }
    }
}