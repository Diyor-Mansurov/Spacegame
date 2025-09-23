using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float _speed = 4f;
    private Animator _deathAnimation;
    private Collider2D _enemyCollider;
    private AudioSource _explosionSound;
    [SerializeField]
    private GameObject _LaserPrefab;



    // Start is called before the first frame update
    void Start()
    {
        _deathAnimation = gameObject.GetComponent<Animator>();
        if (_deathAnimation != null)
        {

        }
        else
        {
            Debug.Log("_deathAnimation is Null");
        }

        _enemyCollider = gameObject.GetComponent<Collider2D>();

        _explosionSound = GameObject.Find("Explosion_sfx").GetComponent<AudioSource>();
        
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);

        if (transform.position.y <= -3.2f)
        {
            Destroy(this.gameObject);
        }


    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.transform.GetComponent<Player>();
        if (player != null)
        {
            player.Damage();
        }
        if (other.transform.tag == "Player")
        {
            _speed = 0f;
            _enemyCollider.enabled = false;
            _deathAnimation.SetTrigger("OnEnemyDeath");
            _explosionSound.Play();
        }
        else if (other.transform.tag == "Laser")
        {
            _speed = 2f;
            _enemyCollider.enabled = false;
            Destroy(other.gameObject);
            _deathAnimation.SetTrigger("OnEnemyDeath");
            _explosionSound.Play();
            Player playerScore = GameObject.Find("Player").transform.GetComponent<Player>();
            if (playerScore != null)
            {
                playerScore.ScoreAdd();
            }

        }
    }

    private void EnemyDeath()
    {
        Destroy(this.gameObject);

    }

    public void EnemyShootLaser()
    {
        var laserOffset = new Vector3(0, -1f, 0);
        Instantiate(_LaserPrefab, transform.position + laserOffset, Quaternion.identity);
        AudioSource _laserShotSound = GameObject.Find("Laser_Shot").GetComponent<AudioSource>();
         if (_laserShotSound != null)
        {

        } else
        {
            Debug.Log(" _laserShotSound issss null");
        }

        _laserShotSound.Play();
    }
}
