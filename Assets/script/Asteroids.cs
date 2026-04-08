using UnityEngine;

public class Asteroids : MonoBehaviour
{
    [Header("Movement Settings")]
    public float minSpeed = 2f; // Velocità minima
    public float maxSpeed = 4f; // Velocità massima
    public float maxAngularVelocity = 100f; // Velocità di rotazione

    public enum Type { Big, Medium, Small }
    public Type type;

    [Header("References")]
    public GameObject Explosion;
    public int scoreValue = 100;

    [Header("Audio")]
    public AudioClip explosionSound; // Aggiunto: il suono dell'esplosione


    private bool isDestroyed = false;
    private Rigidbody2D rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 1. direzione casuale 
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        // 2.  velocità casuale min e max
        float randomSpeed = Random.Range(minSpeed, maxSpeed);

        // 3. Assegna la velocità 
        rb.linearVelocity = randomDirection * randomSpeed;

        // 4. Assegna rotazione casuale
        rb.angularVelocity = Random.Range(-maxAngularVelocity, maxAngularVelocity);
    }

    // SOSTITUITO OnTriggerEnter2D con OnCollisionEnter2D
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed) return;

        // AGGIUNTO ".gameObject" perché stiamo usando Collision2D e non Collider2D
        bool hitByPlayer = collision.gameObject.CompareTag("Bullet");
        bool hitByEnemy = collision.gameObject.CompareTag("EnemyBullet");

        if (hitByPlayer || hitByEnemy)
        {
            isDestroyed = true;
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);
            }

            // Se colpito dal Player, dividi l'asteroide e dai punti
            if (hitByPlayer)
            {
                if (type == Type.Big)
                {
                    GameManager.Instance.SpawnAsteroid(transform.position, Type.Medium);
                    GameManager.Instance.SpawnAsteroid(transform.position, Type.Medium);
                }
                else if (type == Type.Medium)
                {
                    GameManager.Instance.SpawnAsteroid(transform.position, Type.Small);
                    GameManager.Instance.SpawnAsteroid(transform.position, Type.Small);
                }

                GameManager.Instance.AddScore(scoreValue);
            }

            // Logica comune: l'asteroide sparisce e viene contato nel GameManager
            GameManager.Instance.AsteroidDestroyed();

            if (Explosion != null)
                Instantiate(Explosion, transform.position, Quaternion.identity);

            // Distruggi il proiettile e l'asteroide
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}