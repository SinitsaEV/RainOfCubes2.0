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
            actionOnRelease: (spawnable) => ActionOnRelease(spawnable),
            actionOnDestroy: (spawnable) => Destroy(spawnable.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolDefaultCapacity,
            maxSize: _poolCapacity);
    }

    public T SpawnAtPosition(float lifeTime, Vector3 position)
    {
        T spawnable = _pool.Get();
        spawnable.SetParameters(lifeTime, position);

        return spawnable;
    }

    private void ActionOnRelease(T spawnable)
    {
        spawnable.ResetParameters();
        spawnable.gameObject.SetActive(false);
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

    private void OnDied(T spawnable, Vector3 position)
    {
        _pool.Release(spawnable);
        spawnable.OnDespawned -= OnDied;
    }
}
