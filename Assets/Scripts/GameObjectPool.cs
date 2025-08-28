using System.Collections.Generic;
using UnityEngine;

public class GameObjectPool<T> where T : MonoBehaviour
{
    private int _initialPoolSize = 20;
    private GameObject _gameObjectPrefab;
    private Queue<T> _availableObject = new Queue<T>();
    private List<T> _allObject = new List<T>();
    private Transform _transformPoolParent;

    public GameObjectPool(GameObject gameObjectPrefab)
    {
        _gameObjectPrefab = gameObjectPrefab;

        InitializePool();
    }

    private void InitializePool()
    {
        _transformPoolParent = new GameObject($"[{typeof(T)}Pool]").transform;

        for (int i = 0; i < _initialPoolSize; i++)
            CreateNewObj();
    }

    private T CreateNewObj()
    {
        var @object = GameObject.Instantiate(_gameObjectPrefab, _transformPoolParent);
        T newObject = @object.GetComponent<T>();

        @object.SetActive(false);
        _allObject.Add(newObject);
        _availableObject.Enqueue(newObject);

        return newObject;
    }

    public T GetObj()
    {
        T @object;

        if (_availableObject.Count > 0)
        {
            @object = _availableObject.Dequeue();
        }
        else
        {
            @object = CreateNewObj();
            if (@object == null) return null;
            GetObj();
        }

        @object.gameObject.SetActive(true);
        return @object;
    }

    public void ReturnObj(T @object)
    {
        if (@object != null && @object.gameObject.activeSelf)
        {
            @object.gameObject.SetActive(false);
            _availableObject.Enqueue(@object);
        }
    }

    public void ReturnAllObject()
    {
        foreach (var @object in _allObject)
            if (@object.gameObject.activeSelf)
            {
                @object.gameObject.SetActive(false);
                _availableObject.Enqueue(@object);
            }
    }
}