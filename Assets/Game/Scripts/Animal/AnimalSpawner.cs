using Unity.Mathematics;
using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [SerializeField] private Animal[] _animals;
    [SerializeField] private int _spawnInterval = 2;
    [SerializeField] private float _minXSpawnPosition = -14f;
    [SerializeField] private float _maxXSpawnPosition = 14f;
    [SerializeField] float _zSpawnPositon = 15;

    private float _currentTimer;    

    private void Start()
    {
        SpawnAnimal();
    }

    private void Update()
    {
        _currentTimer += Time.deltaTime;
        if (_currentTimer >= _spawnInterval)
        {
            SpawnAnimal();
            _currentTimer = 0f;
        }
    }

    private void SpawnAnimal()
    {
        int randomIndex = UnityEngine.Random.Range(0, _animals.Length);        
        Instantiate(_animals[randomIndex], GetRandomPosition(), quaternion.identity);;
    }

    private Vector3 GetRandomPosition()
    {
        float randomXPosition = UnityEngine.Random.Range(_minXSpawnPosition, _maxXSpawnPosition);
        return new Vector3(randomXPosition, 0f, _zSpawnPositon);
    }
}
