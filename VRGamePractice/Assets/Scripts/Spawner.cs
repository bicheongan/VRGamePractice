using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _enemyPrefab;
    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _enemy;
    [SerializeField] private int _maxSpawnCount = 10;
    [SerializeField] private int _spawnCount = 0;
    [SerializeField] private float _minX, _maxX;
    [SerializeField] private float _minY, _maxY;

    public void SpawnStart()
    {
        if(GameManager.Instance._start == true) 
        { 
            StartCoroutine(SpawnDelay());
        }
    }
    private void Spawn()
    {
        float x = Random.Range(_minX, _maxX);
        float y = Random.Range(_minY, _maxY);
        int RandomEnemy = Random.Range(0, _enemyPrefab.Length);

        Vector3 pos = new Vector3(x, 0 ,y);
        GameObject enemy = Instantiate(_enemyPrefab[RandomEnemy], pos, Quaternion.identity);

        ChaseTarget ToPlayer = enemy.GetComponent<ChaseTarget>();
        ToPlayer._player = _player;

        Enemy enemys = enemy.GetComponent<Enemy>();

        IDamageable damageable = _player.GetComponent<IDamageable>();

        enemys.SetTarget(damageable);
    }

    private IEnumerator SpawnDelay()
    {
        for (int i = 0; i < _maxSpawnCount; i++)
        {
            Spawn();
            yield return new WaitForSeconds(1f);
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 center = new Vector3(
            (_minX + _maxX) * 0.5f,
            transform.position.y,
            (_minY + _maxY) * 0.5f);

        Vector3 size = new Vector3(
            _maxX - _minX,
            0.1f,
            _maxY - _minY);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);
    }
}
