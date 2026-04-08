using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;

[System.Serializable] // Permette a Unity di vedere e salvare questa classe
public class Entry
{
    public string name; // Le 3 lettere del giocatore
    public int score;   // Il punteggio ottenuto
}

[System.Serializable]
public class LeaderboardData
{
    // Una lista che contiene vari oggetti "Entry" (la nostra Top 10)
    public List<Entry> entries = new List<Entry>();
}
public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;
    public TMP_InputField nameInputField; // Assegna un InputField (limitato a 3 caratteri)
    public TextMeshProUGUI displayTable; // Testo dove mostrerai la classifica
    public GameObject leaderboardPanel; 
    public UnityEngine.UI.Button submitButton; // Trascina qui il tuo bottone nell'Inspector

    private string filePath;
    private LeaderboardData data = new LeaderboardData();
    private int currentScore;
  

    void Awake()
    {
        Instance = this; // Rende lo script accessibile da altri (Singleton)
                         // Crea il percorso del file: su Windows di solito è in AppData/LocalLow/TuoNome/TuoGioco
        filePath = Application.persistentDataPath + "/leaderboard.json";
        LoadData(); // Carica i dati salvati all'avvio
        nameInputField.characterLimit = 3; // Impedisce di scrivere più di 3 lettere
        nameInputField.gameObject.SetActive(false); // Nasconde l'input finché non serve
    }
   public void CheckNewScore(int score)
    {
        currentScore = score;
        leaderboardPanel.SetActive(true);

        // Se la classifica ha meno di 10 persone O il tuo punteggio batte l'ultimo
        bool isRecord = data.entries.Count < 10 || (data.entries.Count > 0 && score > data.entries.Last().score);

        if (isRecord)
        {
            nameInputField.gameObject.SetActive(true);
            nameInputField.interactable = true; // Forza l'interazione
            nameInputField.text = "";

            // Importante: usiamo una piccola correzione per il TimeScale 0
            nameInputField.ActivateInputField();
            nameInputField.Select();
        }
        else
        {
            nameInputField.gameObject.SetActive(false);
        }

        UpdateDisplay();
    }
    public void SubmitScore()
    {
        string name = nameInputField.text.ToUpper(); // Prende il nome e lo fa MAIUSCOLO
        if (string.IsNullOrEmpty(name)) name = "AAA"; // Se vuoto, mette un nome di default

        if (submitButton != null) submitButton.interactable = false;

        data.entries.Add(new Entry { name = name, score = currentScore }); // Aggiunge il record

        // LINQ: Ordina i punteggi dal più alto al più basso e ne tiene solo i migliori 10
        data.entries = data.entries.OrderByDescending(e => e.score).Take(10).ToList();

        SaveData();      // Scrive su file
        UpdateDisplay(); // Rinfresca la UI
        nameInputField.gameObject.SetActive(false); // Nasconde l'input
    }
    void UpdateDisplay()
    {
        displayTable.text = "TOP 10\n";
        foreach (var entry in data.entries)
        {
            displayTable.text += $"{entry.name} - {entry.score}\n";
        }
    }
    void SaveData()
    {
        // Trasforma la lista di oggetti in una stringa di testo (formato JSON)
        string json = JsonUtility.ToJson(data);
        // Scrive fisicamente la stringa nel file sul disco
        File.WriteAllText(filePath, json);
    }

    void LoadData()
    {
        if (File.Exists(filePath))
        { // Se il file esiste già...
            string json = File.ReadAllText(filePath); // Legge il testo
                                                      // Trasforma il testo JSON di nuovo in oggetti C# (la lista entries)
            data = JsonUtility.FromJson<LeaderboardData>(json);
        }
    }
}