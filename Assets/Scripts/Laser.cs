using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField]
    private float _speed = 30f;
    [SerializeField]
    private float _enemySpeed = 20f;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.tag == "Laser")
        {
            transform.Translate(Vector3.up * _speed * Time.deltaTime);
        }
        else if (transform.tag == "Enemy_laser")
        {
            transform.Translate(Vector3.down * _enemySpeed * Time.deltaTime);
        }



        if (transform.position.y > 8f || transform.position.y < -2f)
        {
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (transform.tag == "Enemy_laser" && other.transform.tag == "Player")
        {
            Player player = other.transform.GetComponent<Player>();
            if (player != null)
            {
                player.Damage();
            }

            Destroy(this.gameObject);
        }
    }

}
