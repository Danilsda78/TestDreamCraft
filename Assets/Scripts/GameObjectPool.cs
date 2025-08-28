using System;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPool<T> where T : MonoBehaviour
{
    // bad code :(
    public static GameObjectPool<T> Instance
    {
        get
        {
            if (_instance == null)
                throw new Exception($"Instance is null");

            return _instance;
        }
    }

    private static GameObjectPool<T> _instance = null;
    private int _initialPoolSize = 20;
    private GameObject _gameObjectPrefab;
    private Queue<T> _availableObject = new Queue<T>();
    private List<T> _allObject = new List<T>();
    private Transform _transformPoolParent;

    public GameObjectPool(GameObject gameObjectPrefab)
    {
        _instance = this;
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
        GameObject bulletObject = GameObject.Instantiate(_gameObjectPrefab, _transformPoolParent);
        T newObject = bulletObject.GetComponent<T>();

        bulletObject.SetActive(false);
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
        foreach (var bullet in _allObject)
            if (bullet.gameObject.activeSelf)
            {
                bullet.gameObject.SetActive(false);
                _availableObject.Enqueue(bullet);
            }
    }
}