using UnityEngine;
using UnityEngine.Assertions.Must;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody2D rb;
    float forwardInput;
    public float forwardSpeed;
    float turnInput;
    public float turnSpeed;
    public GameObject bulletPrefab;
    private bool isDead = false;
    public AudioClip shootSound;
    private AudioSource audioSource;
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        forwardInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
       if(Input.GetKeyDown(KeyCode.DownArrow)|| Input.GetKeyDown(KeyCode.S))
        {
            TeleportRandomly();
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab,transform.position,transform.rotation);
            if (shootSound != null)
            {
                audioSource.PlayOneShot(shootSound);
            }
        }
    }

    private void FixedUpdate()
    {
        if (forwardInput > 0)
        {
            rb.AddForce(transform.up * forwardSpeed * forwardInput);

        }
        if (turnInput != 0) 
        {
            float rotationAmount = -turnInput*turnSpeed*Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation+  rotationAmount);
        }
       
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Controlla se l'oggetto è un Asteroid, il disco nemico o un proiettile nemico
        if ((collision.gameObject.CompareTag("Asteroid") ||
             collision.gameObject.CompareTag("Enemy") ||
             collision.gameObject.CompareTag("EnemyBullet")) && !isDead)
        {
            isDead = true;
            gameObject.SetActive(false); // Disattiva il player

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerDied();
            }
        }
    }
    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            Debug.Log("vita-1");
             transform.position = Vector3.zero;

        }
    }*/
    void TeleportRandomly()
    {
     
        float distanceZ = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

        Vector2 screenBottomLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, distanceZ));
        Vector2 screenTopRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, distanceZ));

        float randomX = Random.Range(screenBottomLeft.x, screenTopRight.x);
        float randomY = Random.Range(screenBottomLeft.y, screenTopRight.y);

        transform.position = new Vector3(randomX, randomY, transform.position.z);
        rb.linearVelocity = Vector2.zero; // no inerzia dopo il teleport

    }



}
