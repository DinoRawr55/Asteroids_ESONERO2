using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] bigAsteroids;
    public GameObject[] medAsteroids;
    public GameObject[] smallAsteroids;

    public Dictionary<Asteroids.Type, GameObject[]> asteroids;

    public static GameManager Instance { get; private set; }

    public int numInitialAsteroid = 4;
    public int currentNumAsteroids = 0;
    public float SpawnRadius = 3;
    public int score;

    [Header("Player")]
    public Transform player;
    public int lives = 3;
    public float respawnDelay = 2f;
    public bool gameStarted = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        asteroids = new Dictionary<Asteroids.Type, GameObject[]>
        {
            { Asteroids.Type.Big, bigAsteroids },
            { Asteroids.Type.Medium, medAsteroids },
            { Asteroids.Type.Small, smallAsteroids }
        };
    }

    private void Start()
    {
        Time.timeScale = 0f; // FERMA IL TEMPO ALL'AVVIO
        ResetGame();
    }
    public void StartGame()
    {
        Time.timeScale = 1f; // Fa ripartire il tempo a velocità normale
        gameStarted = true;
    }

    // --- GESTIONE ONDATE ---

    private void SpawnInitialAsteroids()
    {
        for (int i = 0; i < numInitialAsteroid; i++)
        {
            float RandomAngle = Random.Range(0f, 360f);
            Vector3 SpawnPos = new Vector3(Mathf.Cos(RandomAngle) * SpawnRadius, Mathf.Sin(RandomAngle) * SpawnRadius, 0);
            SpawnAsteroid(SpawnPos, Asteroids.Type.Big);
        }
    }

    public void SpawnAsteroid(Vector2 position, Asteroids.Type type)
    {
        GameObject asteroidsPrefab = asteroids[type][Random.Range(0, asteroids[type].Length)];
        Instantiate(asteroidsPrefab, position, Quaternion.identity);
        currentNumAsteroids++;
    }

    public void AsteroidDestroyed()
    {
        currentNumAsteroids--;

        if (currentNumAsteroids <= 0)
        {
            Invoke("StartNextLevel", 2f);
        }
    }

    void StartNextLevel()
    {
        currentNumAsteroids = 0;
        numInitialAsteroid++;
        SpawnInitialAsteroids();
    }

    // -----------------------

    public void AddScore(int amount)
    {
        score += amount;
        UIManager.Instance.UpdateScore(score);
    }

    public enum GameState
    {
        Playing,
        Respawning,
        GameOver
    }

    public void PlayerDied()
    {
        lives--;

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            StartCoroutine(RespawnPlayer());
        }
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateLives(lives);
    }

    IEnumerator RespawnPlayer()
    {
        if (player == null)
        {
            Debug.LogError("Player reference missing!");
            yield break;
        }

        yield return new WaitForSeconds(respawnDelay);

        player.position = Vector3.zero;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;

        player.gameObject.SetActive(true);
        player.GetComponent<PlayerInvincibility>()
              .StartInvincibility(2f);
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");

        // Controlla se la UI esiste prima di usarla
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver(score);
        }
        else
        {
            Debug.LogError("Manca l'UIManager nella scena!");
        }

        // Chiama la classifica
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.CheckNewScore(score);
        }

        Time.timeScale = 0f;
    }
    public void ResetGame()
    {
        score = 0;
        lives = 3;
        currentNumAsteroids = 0;
        numInitialAsteroid = 4;

        UIManager.Instance.UpdateScore(score);
        UIManager.Instance.UpdateLives(lives);
        UIManager.Instance.HideGameOver();

        foreach (Asteroids a in FindObjectsByType<Asteroids>(FindObjectsSortMode.None)) //controlla cosa ce in scena 
        {
            Destroy(a.gameObject); //distrugge tutte le asteroidi a.==all
        }
        foreach (EnemySaucer e in FindObjectsByType<EnemySaucer>(FindObjectsSortMode.None))
        {
            Destroy(e.gameObject);
        }
        foreach (GameObject b in GameObject.FindGameObjectsWithTag("Bullet")) Destroy(b);
        foreach (GameObject eb in GameObject.FindGameObjectsWithTag("EnemyBullet")) Destroy(eb);

        if (player != null)
        {
            player.gameObject.SetActive(true);
            player.position = Vector3.zero;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0;

            player.GetComponent<PlayerInvincibility>()
                  .StartInvincibility(2f);
        }

        SpawnInitialAsteroids();
    }
}