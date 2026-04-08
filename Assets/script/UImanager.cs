using UnityEngine;
using TMPro;
using UnityEngine.UI; // AGGIUNTO: Necessario per far funzionare lo Slider

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public GameObject gameOverPanel;

    [Header("Menu Panels")]
    public GameObject startPanel;

    [Header("Options Menu")]
    public GameObject optionsPanel;   // Il nuovo pannello opzioni
    public Slider volumeSlider;       // Lo slider del volume
    public AudioSource musicSource;   // L'AudioSource che riproduce la musica di sottofondo

    private float previousTimeScale;  // Ricorda la velocità del gioco prima di aprire le opzioni

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        startPanel.SetActive(true); // Mostra il pannello di start all'avvio

        // Assicurati che il pannello opzioni sia chiuso all'avvio
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        // Allinea lo slider al volume reale della musica all'avvio
        if (musicSource != null && volumeSlider != null)
        {
            volumeSlider.value = musicSource.volume;
        }
    }

    public void OnPlayButtonPressed()
    {
        startPanel.SetActive(false); // Nascondi il menu
        GameManager.Instance.StartGame(); // Fai partire il gioco e il tempo
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }

    public void ShowGameOver(int finalScore)
    {
        gameOverPanel.SetActive(true);
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.CheckNewScore(finalScore);
        }
    }

    public void HideGameOver()
    {
        gameOverPanel.SetActive(false);
    }

    public void BackToMainMenu()
    {
        gameOverPanel.SetActive(false);
        startPanel.SetActive(true);

        // Chiamiamo il reset del gioco ma teniamo il tempo fermo
        GameManager.Instance.ResetGame();
        Time.timeScale = 0f;
    }

    // ==========================================
    // SEZIONE OPZIONI E AUDIO
    // ==========================================

    public void OpenOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);

            // Salva lo stato attuale del tempo e metti in pausa
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);

            // Ripristina il tempo (a 0 se eravamo nel menu, a 1 se eravamo in gioco)
            Time.timeScale = previousTimeScale;
        }
    }

    // Questa funzione viene chiamata automaticamente dallo Slider
    public void SetVolume(float value)
    {
        if (musicSource != null)
        {
            musicSource.volume = value;
        }
    }

    public void QuitGame()
    {
        // Questo scriverà il messaggio nella console di Unity
        Debug.Log("Game closed");

        // Questo chiuderà effettivamente il gioco quando lo esporterai (build)
        Application.Quit();
    }
}