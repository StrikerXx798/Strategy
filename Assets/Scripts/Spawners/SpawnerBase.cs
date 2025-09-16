using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public abstract class SpawnerBase<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _maxPoolSize;

    private ObjectPool<T> _pool;
    private List<T> _activeItems;

    protected T Prefab => _prefab;

    private void Awake()
    {
        _activeItems = new List<T>();
        _pool = new ObjectPool<T>
        (
            createFunc: CreatePooledItem,
            actionOnGet: OnGetPooledItem,
            actionOnRelease: OnReleasePooledItem,
            actionOnDestroy: OnDestroyPooledItem,
            defaultCapacity: _maxPoolSize,
            maxSize: _maxPoolSize,
            collectionCheck: true
        );
    }

    protected T SpawnItem()
    {
        return _pool.Get();
    }

    protected virtual T CreatePooledItem()
    {
        return Instantiate(_prefab);
    }

    protected virtual void OnGetPooledItem(T item)
    {
        item.gameObject.SetActive(true);
        _activeItems.Add(item);
    }

    private void OnDestroyPooledItem(T item)
    {
        Destroy(item.gameObject);
    }

    private void OnReleasePooledItem(T item)
    {
        item.gameObject.SetActive(false);
        _activeItems.Remove(item);
    }

    public IReadOnlyList<T> GetPooledItems()
    {
        return _activeItems;
    }
}