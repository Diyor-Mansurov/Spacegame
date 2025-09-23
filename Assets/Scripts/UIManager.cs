using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _scoreText;
    private Player player;


    [SerializeField]
    private Sprite[] _liveSprites;
    [SerializeField]
    private Image _livesImage;
    [SerializeField]
    private TextMeshProUGUI _gameOverText;
    [SerializeField]
    private TextMeshProUGUI _restartText;
    private bool _playerDied = false;


    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").transform.GetComponent<Player>();
        if (player != null)
        {

        }
        else
        {
            Debug.Log("Player is null");
        }
    }

    // Update is called once per frame
    void Update()
    {
        _scoreText.text = "Score: " + player._score;

        if (_playerDied == true)
        {
            Reset();
        }
        
    }

    public void LivesImageChange(int currentLives)
    {
        _livesImage.sprite = _liveSprites[currentLives];
    }

    public void GameOverAppear()
    {
        StartCoroutine(GameOverFlick());
        _restartText.gameObject.SetActive(true);
        _playerDied = true;
    }

    IEnumerator GameOverFlick()
    {
        while (true)
        {   
            _gameOverText.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            _gameOverText.gameObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void Reset()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    
}
