using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public GameObject[] hazards;
    public Transform player;

    public GameObject startMenu;
    public GameObject gameCanvas;
    public GameObject gameOver;
    public GameObject gameObjects;
    public GameObject powerUp;
    public Transform[] powerupSpawns;
    public bool isPlaying = false;

    public TMP_Text recentScore;
    public TMP_Text highScore;
    public TMP_Text scoreText;

    public int score = 0;
    public int powerupEaten = 0;

    private int highestScore = 0;
    public float timer = 30;

    void Start()
    {
        SpawnHazards();

        startMenu.SetActive(true);
        gameCanvas.SetActive(false);
        gameOver.SetActive(false);
        gameObjects.SetActive(false);


        for (int i = 0; i < 5; i++)
        {
            Vector3 newPosition = Vector3.zero;
            newPosition.x = Random.Range(-19.5f, 19.5f);
            newPosition.y = newPosition.y = player.position.y; 
            GameObject newPowerup = Instantiate(powerUp, newPosition, Quaternion.identity);
          
           
        }
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (startMenu.activeSelf == true)
            {
                StartGame();
            }
            else if (gameOver.activeSelf == true)
            {
                Restart();
            }
        }

        if (isPlaying == true)
        {
            
            timer -= Time.deltaTime;

            scoreText.text = "Score: " + score
                + "\nTime: " + Mathf.CeilToInt(timer)
                + "\nPowerUp: " + powerupEaten;

            if (timer <= 0)
            {
                EndGame();
            }
        }
    }

    void SpawnHazards()
    {
        for (int i = 0; i < hazards.Length; i++)
        {
            hazards[i] = Instantiate(hazards[i]);
            hazards[i].GetComponent<Hazard>().player = player;
            hazards[i].SetActive(true);
            hazards[i].transform.SetParent(gameObjects.transform);
        }
    }

    public void ResetHazards()
    {
        for (int i = 0; i < hazards.Length; i++)
        {
            hazards[i].GetComponent<Hazard>().ResetFollowing();
        }
    }

    public void StartGame()
    {
        score = 0;
        timer = 30;

        startMenu.SetActive(false);
        gameCanvas.SetActive(true);
        gameOver.SetActive(false);
        gameObjects.SetActive(true);

        isPlaying = true;
    }

    public void EndGame()
    {
        isPlaying = false;

        player.GetComponent<PlayerBehavior>().ResetPlayer();

        gameCanvas.SetActive(false);
        gameObjects.SetActive(false);
        gameOver.SetActive(true);

        if (score > highestScore)
        {
            highestScore = score;
        }

        recentScore.text = "Recent Score: " + score;
        highScore.text = "High Score: " + highestScore;
    }

    public void Restart()
    {
        isPlaying = false;

        startMenu.SetActive(true);
        gameCanvas.SetActive(false);
        gameOver.SetActive(false);
        gameObjects.SetActive(false);
    }
}