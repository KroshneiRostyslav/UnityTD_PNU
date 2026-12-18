using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _waypointParent;
    [SerializeField] private Transform _enemiesParent;

    [Header("Enemy prefabs")]
    [SerializeField] private Enemy _goblin;
    [SerializeField] private Enemy _orc;
    [SerializeField] private Enemy _ghost;

    [Header("Wave settings")]
    [SerializeField] private int _enemiesPerWave = 5;
    [SerializeField] private int _enemiesIncreasePerWave = 2;
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private float _timeBetweenWaves = 5f;

    private int _currentWave = 0;

    private void Start()
    {
        StartCoroutine(StartWaves());
    }

    private IEnumerator StartWaves()
    {
        while (!PlayerManager.Instance.IsGameOver)
        {
            _currentWave++;

            Debug.Log($"Starting wave {_currentWave}");

            yield return StartCoroutine(SpawnWave());

            while (_enemiesParent.childCount > 0)
            {
                if (PlayerManager.Instance.IsGameOver)
                    yield break;

                yield return null;
            }

            Debug.Log($"Wave {_currentWave} completed!");

            yield return new WaitForSeconds(_timeBetweenWaves);
        }
    }

    private IEnumerator SpawnWave()
    {
        int enemiesToSpawn = _enemiesPerWave +
                             (_currentWave - 1) * _enemiesIncreasePerWave;

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            if (PlayerManager.Instance.IsGameOver)
                yield break;

            Spawn();

            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void Spawn()
    {
        Enemy enemy = GetRandomEnemy();

        Transform spawnPoint = _waypointParent.GetChild(0);

        Instantiate(
            enemy,
            spawnPoint.position + new Vector3(0, 0, -2),
            Quaternion.identity,
            _enemiesParent
        );
    }

    private Enemy GetRandomEnemy()
    {
        int maxType = _currentWave >= 5 ? 3 :
                      _currentWave >= 3 ? 2 : 1;

        int random = Random.Range(0, maxType + 1);

        switch (random)
        {
            case 0:
                return _goblin;

            case 1:
                return _orc;

            default:
                return _ghost;
        }
    }
}