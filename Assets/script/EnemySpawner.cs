using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRate = 15f; // Secondi tra un UFO e l'altro
    public float verticalMargin = 2f; // Evita che spawni troppo vicino ai bordi alti/bassi

    private float nextSpawnTime;

    void Update()
    {
        // Spawna l'UFO solo se il gioco è avviato e il timer è scaduto
        if (GameManager.Instance != null && Time.time > nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        // Calcola i confini della telecamera in coordinate mondo
        float distanceZ = Mathf.Abs(Camera.main.transform.position.z);
        Vector2 bottomLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, distanceZ));
        Vector2 topRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, distanceZ));

        // Scegli se spawnare a sinistra o a destra
        bool spawnLeft = Random.value > 0.5f;
        float spawnX = spawnLeft ? bottomLeft.x - 1f : topRight.x + 1f;

        // Scegli un'altezza Y casuale (con un po' di margine dai bordi)
        float spawnY = Random.Range(bottomLeft.y + verticalMargin, topRight.y - verticalMargin);

        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0);

        // Crea l'UFO
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
