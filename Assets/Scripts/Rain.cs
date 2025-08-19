using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rain : MonoBehaviour
{
    private Spawner<Cube> _cubeSpawner = new Spawner<Cube>();
    private Spawner<Bomb> _bombSpawner = new Spawner<Bomb>();

    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private Bomb _bombPrefab;

    [SerializeField] private ColorChanger _colorChanger;

    [SerializeField] private float _height;
    [SerializeField] private MeshCollider _spawnPlaceMesh;

    private float _maxLifeTime = 5f;
    private float _minLifeTime = 2f;
    private bool _isRaining = true;
    private float _delay = 1f;
    private WaitForSeconds _time;

    private void Awake()
    {
        _cubeSpawner.Initialize(_cubePrefab);
        _bombSpawner.Initialize(_bombPrefab);
        _time = new WaitForSeconds(_delay);
        StartRain();
    }

    private IEnumerator SpawnCubesCoroutine()
    {
        while (_isRaining)
        {
            ISpawnable<Cube> spawnable = _cubeSpawner.SpawnAtPosition(GetRandomSpawnPosition());
            spawnable.OnDespawned += OnCubeDied;
            yield return _time;
        }
    }

    private void StartRain()
    {

    }

    private void OnCubeDied(ISpawnable<Cube> spawnable, Vector3 lastPosition)
    {
        spawnable.OnDespawned -= OnCubeDied;
        ISpawnable<Bomb> bomb = _bombSpawner.SpawnAtPosition(lastPosition);
    }

    private void OnBombDied(ISpawnable<Bomb> spawnable, Vector3 lastPosition)
    {
        spawnable.OnDespawned -= OnBombDied;
        //Explode
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Bounds bounds = _spawnPlaceMesh.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        return new Vector3(randomX, _height + bounds.max.y, randomZ);
    }

    private float GetRandomLifeTime()
    {
        return Random.Range(_minLifeTime, _maxLifeTime);
    }
}
