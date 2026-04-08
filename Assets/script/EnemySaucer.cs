using UnityEngine;

public class EnemySaucer : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;
    public float verticalOscillation = 1f; // Quanto "oscilla" su e giù
    public float changeDirectionInterval = 2f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float fireRate = 2f;
    public float bulletSpeed = 5f;

    [Header("Audio")]
    public AudioClip shootSound;       // Suono quando l'UFO spara
    public AudioClip explosionSound;   // Suono quando l'UFO esplode
    private AudioSource audioSource;   // L'altoparlante dell'UFO

    private Rigidbody2D rb;
    private Transform player;
    private float nextFireTime;
    private Vector2 moveDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Recupera il componente AudioSource
        audioSource = GetComponent<AudioSource>();

        // Cerca il player nella scena (assicurati che abbia il tag "Player")
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        float startDir = transform.position.x < 0 ? 1f : -1f; // Se è a sinistra va a destra, e viceversa
        moveDirection = new Vector2(startDir, Random.Range(-0.5f, 0.5f)).normalized;

        // Cambia direzione verticale periodicamente
        InvokeRepeating(nameof(ChangeVerticalDirection), changeDirectionInterval, changeDirectionInterval);
    }

    void Update()
    {
        // Sparo mirato al giocatore
        if (player != null && player.gameObject.activeSelf && Time.time > nextFireTime)
        {
            ShootAtPlayer();
        }

        CheckScreenBounds();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * speed;
    }

    void ChangeVerticalDirection()
    {
        // Cambia solo la componente Y per simulare il movimento erratico dell'originale
        moveDirection.y = Random.Range(-verticalOscillation, verticalOscillation);
        moveDirection = moveDirection.normalized;
    }

    void ShootAtPlayer()
    {
        nextFireTime = Time.time + fireRate;

        // Calcola la direzione verso il player
        Vector2 direction = (player.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Crea il proiettile ruotato verso il player
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle - 90));

        // Riproduci il suono dello sparo
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        // Se il proiettile ha un Rigidbody2D, gli diamo velocità
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            bulletRb.linearVelocity = direction * bulletSpeed;
        }
    }

    void CheckScreenBounds()
    {
        Vector3 screenPos = Camera.main.WorldToViewportPoint(transform.position);

        // Distrugge l'UFO se esce a sinistra, destra, SOPRA o SOTTO
        if (screenPos.x < -0.2f || screenPos.x > 1.2f ||
            screenPos.y < -0.2f || screenPos.y > 1.2f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Se viene colpito dal proiettile del Player o se si scontra con il Player stesso
        if (collision.gameObject.CompareTag("Bullet") || collision.gameObject.CompareTag("Player"))
        {
            // Riproduci il suono dell'esplosione PRIMA di distruggere l'oggetto
            // Usiamo PlayClipAtPoint perché se usassimo audioSource.PlayOneShot, 
            // il suono verrebbe tagliato immediatamente dal Destroy(gameObject)
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);
            }

            // Assegna i punti solo se colpito da un proiettile
            if (collision.gameObject.CompareTag("Bullet"))
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(1000);
                }
            }

            // Distruggi l'UFO
            Destroy(gameObject);
        }
    }
}