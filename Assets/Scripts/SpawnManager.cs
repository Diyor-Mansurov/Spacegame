using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _EnemyPrefab;
    [SerializeField]
    private GameObject[] _Powerup;
    [SerializeField]
    private GameObject _EnemyContainer;

    [SerializeField]
    private float _spawnSpeed = 4f;

    private bool _stopSpawning = false;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemyRouitine()
    {
        while (_stopSpawning == false)
        {
            Vector3 randomX = new Vector3(Random.Range(-7.76788f, 7.76788f), 8, 0);
            GameObject newEnemy = Instantiate(_EnemyPrefab, randomX, Quaternion.identity);
            Enemy _enemy = newEnemy.GetComponent<Enemy>();
            if (_enemy != null)
            {
                
            }else
            {
                Debug.Log("_enemy is null");
            }
            int laserShotChance = Random.Range(1, 5);
            if (laserShotChance == 1)
            {
                _enemy.EnemyShootLaser();
                Debug.Log("Shot");
            }
            newEnemy.transform.parent = _EnemyContainer.transform;

            yield return new WaitForSeconds(_spawnSpeed);
        }
    }

    IEnumerator SpawnPowerupRouitine()
    {
        while (_stopSpawning == false)
        {
            Vector3 randomX = new Vector3(Random.Range(-7.76788f, 7.76788f), 8, 0);
            float randomSpawnTime = Random.Range(3f, 10f);
            int randomPowerup = Random.Range(0, 3);
            GameObject newPowerup = Instantiate(_Powerup[randomPowerup], randomX, Quaternion.identity);

            yield return new WaitForSeconds(randomSpawnTime);
        }
    }

    public void OnPlayerDeath()
    {
        _stopSpawning = true;
    }

    public void StartSpawning()
    {
        StartCoroutine(SpawnEnemyRouitine());
        StartCoroutine(SpawnPowerupRouitine());
    }


}
