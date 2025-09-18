using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _EnemyPrefab;
    [SerializeField]
    private GameObject _EnemyContainer;
    [SerializeField]
    private float _spawnSpeed = 5f;

    private bool _stopSpawning = false;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnRouitine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnRouitine()
    {
        while (_stopSpawning == false)
        {
            Vector3 randomX = new Vector3(Random.Range(-7.76788f, 7.76788f), 8, 0);
            GameObject newEnemy = Instantiate(_EnemyPrefab, randomX, Quaternion.identity);
            newEnemy.transform.parent = _EnemyContainer.transform;

            yield return new WaitForSeconds(_spawnSpeed);
        }
    }

    public void OnPlayerDeath()
    {
        _stopSpawning = true;
    }
}
