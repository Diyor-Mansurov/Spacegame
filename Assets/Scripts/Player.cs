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
    private UIManager _uiManager;
    private bool _tripleshotActive = false;
    private bool _speedActive = false;
    [SerializeField]
    private bool _shieldActive = false;
    [SerializeField]
    private GameObject _tripleshot;
    [SerializeField]
    private float _speedMultiplier = 2f;
    [SerializeField]
    private GameObject _shieldVisualizer;
    [SerializeField]
    private GameObject _rightEngineDamage;
    [SerializeField]
    private GameObject _leftEngineDamage;
    [SerializeField]
    public int _score;
    private AudioSource _laserShotSound;
    private AudioSource _PowerUpPickupSound;




    void Start()
    {
        //Current position
        transform.position = new Vector3(0, 0, 0);
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();

        if (_spawnManager == null)
        {
            Debug.Log("_spawnManager is Null");
        }

        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();

        if (_uiManager == null)
        {
            Debug.Log("_uiManager is Null");
        }

        _laserShotSound = GameObject.Find("Laser_Shot").GetComponent<AudioSource>();
        _PowerUpPickupSound = GameObject.Find("Power_up_pickup").GetComponent<AudioSource>();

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

        if (_tripleshotActive == true)
        {
            Instantiate(_tripleshot, transform.position + laserOffset, Quaternion.identity);
        }
        else
        {
            Instantiate(_LaserPrefab, transform.position + laserOffset, Quaternion.identity);
        }

        _laserShotSound.Play();
    }

    void CalculateMovement()
    {
        //WASD movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        if (_speedActive == false)
        {
            transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * _speed * Time.deltaTime);
        }
        else if (_speedActive == true)
        {
            transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * _speed * _speedMultiplier * Time.deltaTime);
        }


        //BOUNDS
        float hor = transform.position.x;
        float ver = transform.position.y;

        if (hor <= -9.836282)
        {
            //transform.position = new Vector3(-7.76788f, ver, 0) ; // Stop
            transform.position = new Vector3(9.836282f, ver, 0); // Teleport
        }
        else if (hor >= 9.836282)
        {
            transform.position = new Vector3(-9.836282f, ver, 0); // Teleport
            //transform.position = new Vector3(7.76788f, ver, 0); // Stop
        }
        else if (ver <= -1.590198)
        {
            transform.position = new Vector3(hor, -1.590198f, 0); // Stop
        }
        else if (ver >= 6.815514)
        {
            transform.position = new Vector3(hor, 6.815514f, 0); //Stop
        }
    }

    public void Damage()
    {

        if (_shieldActive == true)
        {
            _shieldVisualizer.SetActive(false);
            _shieldActive = false;
            Debug.Log("Shield worked");
            return;
        }
        else
        {
            _lives--;
            _uiManager.LivesImageChange(_lives);
        }

        if (_lives == 2)
        {
            _rightEngineDamage.SetActive(true);
        }
        else if (_lives == 1)
        {
            _leftEngineDamage.SetActive(true);

        }
        else if (_lives <= 0)
        {
            Destroy(this.gameObject);
            _spawnManager.OnPlayerDeath();
            _uiManager.GameOverAppear();
        }

    }


    public void TripleShotActive()
    {
        _tripleshotActive = true;
        StartCoroutine(PowerDownRoutine(() => _tripleshotActive = false));
        _PowerUpPickupSound.Play();
    }

    public void SpeedActive()
    {
        _speedActive = true;
        StartCoroutine(PowerDownRoutine(() => _speedActive = false));
        _PowerUpPickupSound.Play();
    }
    public void ShieldActive()
    {
        _shieldActive = true;
        _shieldVisualizer.SetActive(true);
        _PowerUpPickupSound.Play();

    }

    IEnumerator PowerDownRoutine(System.Action PowerupActive)
    {
        yield return new WaitForSeconds(5f);
        PowerupActive();
    }

    public void ScoreAdd()
    {
        _score += 10;
    }

 

    
}
