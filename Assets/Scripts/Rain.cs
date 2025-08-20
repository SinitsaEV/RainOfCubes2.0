using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CubeSpawner))]
[RequireComponent(typeof(BombSpawner))]
[RequireComponent(typeof(Exploder))]
public class Rain : MonoBehaviour
{
    private CubeSpawner _cubeSpawner;
    private Spawner<Bomb> _bombSpawner;
    private Exploder _exploder;

    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private Bomb _bombPrefab;

    [SerializeField] private ColorChanger _colorChanger;

    [SerializeField] private float _height;
    [SerializeField] private MeshCollider _spawnPlaceMesh;

    private float _maxCubeLifeTime = 5f;
    private float _minCubeLifeTime = 2f;
    private float _maxBombLifeTime = 5f;
    private float _minBombLifeTime = 2f;

    private bool _isRaining = true;
    private float _delay = 1f;
    private WaitForSeconds _time;

    private void Awake()
    {
        _cubeSpawner = GetComponent<CubeSpawner>();
        _bombSpawner = GetComponent<BombSpawner>();
        _exploder = GetComponent<Exploder>();

        _cubeSpawner.Initialize(_cubePrefab);
        _bombSpawner.Initialize(_bombPrefab);

        _time = new WaitForSeconds(_delay);
        StartRain();
    }

    private IEnumerator SpawnCubesCoroutine()
    {
        while (_isRaining)
        {
            ISpawnable<Cube> spawnable = _cubeSpawner.SpawnAtPosition(GetRandomLifeTime(_minCubeLifeTime,_maxCubeLifeTime),GetRandomSpawnPosition());            
            spawnable.OnDespawned += OnCubeDied;
            yield return _time;
        }
    }

    private void StartRain()
    {
        StartCoroutine(SpawnCubesCoroutine());
    }

    private void OnCubeDied(ISpawnable<Cube> spawnable, Vector3 lastPosition)
    {
        spawnable.OnDespawned -= OnCubeDied;
        ISpawnable<Bomb> bomb = _bombSpawner.SpawnAtPosition(GetRandomLifeTime(_minBombLifeTime, _maxBombLifeTime), lastPosition);
        bomb.OnDespawned += OnBombDied;
    }

    private void OnBombDied(ISpawnable<Bomb> spawnable, Vector3 lastPosition)
    {
        spawnable.OnDespawned -= OnBombDied;
        _exploder.Explode(lastPosition);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Bounds bounds = _spawnPlaceMesh.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomZ = Random.Range(bounds.min.z, bounds.max.z);

        return new Vector3(randomX, _height + bounds.max.y, randomZ);
    }

    private float GetRandomLifeTime(float minValue, float maxValue)
    {
        return Random.Range(minValue, maxValue);
    }
}
