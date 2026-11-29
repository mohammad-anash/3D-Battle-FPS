using System.Collections.Generic;
using UnityEngine;

public class GenericPool<T> where T : Component
{
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly Queue<T> _available = new Queue<T>();

    public int AvailableCount => _available.Count;

    public GenericPool(T prefab, int initialSize, Transform parent = null)
    {
        _prefab = prefab;
        _parent = parent;

        for (int i = 0; i < initialSize; i++)
        {
            T obj = CreateNewObject();
            obj.gameObject.SetActive(false);
            _available.Enqueue(obj);
        }
    }

    // Puts the object in place FIRST, and only then turns it on.
    // OnEnable, trails and physics then start at the right position.
    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = GetInactiveObject();

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.gameObject.SetActive(true);

        return obj;
    }

    // For objects that don't care where they start
    public T Get()
    {
        T obj = GetInactiveObject();
        obj.gameObject.SetActive(true);

        return obj;
    }

    public void ReturnToPool(T obj)
    {
        // Ignore an object that is already back, so it never enters the queue twice
        if (obj == null || !obj.gameObject.activeSelf)
            return;

        obj.gameObject.SetActive(false);
        _available.Enqueue(obj);
    }

    private T GetInactiveObject()
    {
        while (_available.Count > 0)
        {
            T obj = _available.Dequeue();

            // Skip objects that were destroyed, for example by a scene change
            if (obj != null)
                return obj;
        }

        // Nothing is free, so the pool grows by one
        T created = CreateNewObject();
        created.gameObject.SetActive(false);

        return created;
    }

    private T CreateNewObject()
    {
        return Object.Instantiate(_prefab, _parent);
    }
}