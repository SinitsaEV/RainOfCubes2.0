using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner<T> : MonoBehaviour where T : MonoBehaviour ,ISpawnable<T>
{
    private T _prefab;
    private ObjectPool<T> _pool;
    private int _poolCapacity = 10;
    private int _poolDefaultCapacity = 10;

    public void Initialize(T prefab)
    {
        _prefab = prefab;

        _pool = new ObjectPool<T>(
            createFunc: () => CreateFunc(),
            actionOnGet: (spawnable) => ActionOnGet(spawnable),
            actionOnRelease: (spawnable) => spawnable.gameObject.SetActive(false),
            actionOnDestroy: (spawnable) => Destroy(spawnable.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolDefaultCapacity,
            maxSize: _poolCapacity);
    }

    public T SpawnAtPosition(Vector3 position)
    {
        T spawnable = _pool.Get();
        spawnable.transform.position = position;

        return spawnable;
    }

    private T CreateFunc()
    {
        T spawnable = Instantiate(_prefab);

        return spawnable;
    }

    private void ActionOnGet(T spawnable)
    {
        spawnable.gameObject.SetActive(true);
        spawnable.OnDespawned += OnDied;
    }

    private void OnDied(T spawnable)
    {
        _pool.Release(spawnable);
        spawnable.OnDespawned -= OnDied;
    }
}
