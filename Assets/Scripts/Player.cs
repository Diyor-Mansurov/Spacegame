using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Types (int, float, bool, string)
    //private float _speed = 3.5f; use "_name" for privates
    // Start is called before the first frame update
    // Public variable can be changed by everything, Private variable only by player
    // [SerializeField] to show private in Unity

    [SerializeField]
    private float _speed = 15f;
    [SerializeField]
    private GameObject _LaserPrefab;
    //public float speed = 3.5f;
    [SerializeField]
    private float _fireRate = 0.5f;
    private float _canFire = -1f;
    [SerializeField]
    private int _lives = 3;
    private SpawnManager _spawnManager;

    void Start()
    {
        //Current position
        transform.position = new Vector3(0, 0, 0);
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();

        if(_spawnManager == null)
        {
            Debug.Log("_spawnManager is Null");
        }
    }

    // Update is called once per frame
    void Update()
    {
        CalculateMovement();
        
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > _canFire)
        {
            ShootLaser();
        }
        

    }

    void ShootLaser()
    {
        var laserOffset = new Vector3(0, 1f, 0);

        _canFire = Time.time + _fireRate;
        Instantiate(_LaserPrefab, transform.position + laserOffset, Quaternion.identity);
        
    }

    void CalculateMovement()
    {
        //WASD movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.right * horizontalInput * _speed * Time.deltaTime);
        transform.Translate(Vector3.up * verticalInput * _speed * Time.deltaTime);


        //BOUNDS
        float hor = transform.position.x;
        float ver = transform.position.y;

        if (hor <= -9.836282)
        {
            //transform.position = new Vector3(-7.76788f, ver, 0) ; // Stop
            transform.position = new Vector3(9.836282f, ver, 0); // Teleport
        } else if (hor >= 9.836282)
        {
            transform.position = new Vector3(-9.836282f, ver, 0); // Teleport
            //transform.position = new Vector3(7.76788f, ver, 0); // Stop
        } else if (ver <= -1.590198)
        {
            transform.position = new Vector3(hor, -1.590198f, 0); // Stop
        } else if (ver >= 6.815514)
        {
            transform.position = new Vector3(hor, 6.815514f, 0); //Stop
        }
    }

    public void Damage()
    {
        _lives--;

        if (_lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            Destroy(this.gameObject);
        }
    }
}
