using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Powerups : MonoBehaviour
{
    [SerializeField]
    private float _speed = 3f;
    [SerializeField] // 0 = Tripleshot, 1 = Speed, 2 = Shield
    private int powerupID;

   
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);
        
        if (transform.position.y <= -3.47f){
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other){
        if (other.transform.tag == "Player")
        {
            Destroy(this.gameObject);
            Player player = other.transform.GetComponent<Player>();
            if (player != null)
            {

                switch (powerupID)
                {
                    case 0: player.TripleShotActive(); break;
                    case 1: player.SpeedActive(); break;
                    case 2: player.ShieldActive(); break;
                    default: break;
                }
                
            }
        }
        else { }
    }
}
