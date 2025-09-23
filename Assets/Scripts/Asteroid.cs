using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [SerializeField]
    private float _rotationSpeed = 100f;
    [SerializeField]
    private GameObject _explosionPrefab;
    private SpawnManager _spawnManager;
     private AudioSource _explosionSound;
    // Start is called before the first frame update
    void Start()
    {
        _spawnManager = GameObject.Find("Spawn_Manager").transform.GetComponent<SpawnManager>();

        if (_spawnManager != null)
        {

        }
        else
        {
            Debug.Log("_spawnManager is null");
        }
        
        _explosionSound = GameObject.Find("Explosion_sfx").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, _rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.tag == "Laser")
        {
            
            Destroy(this.gameObject);
            Destroy(other.gameObject);
            _spawnManager.StartSpawning();
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            _explosionSound.Play();
        }
    }


}
