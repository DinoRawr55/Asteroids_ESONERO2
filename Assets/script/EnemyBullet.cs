using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // Rimuoviamo il metodo Start() con AddForce.
    // La velocità viene assegnata direttamente da EnemySaucer usando rb.linearVelocity.

    void Update()
    {
        // Controlla la posizione rispetto alla telecamera
        Vector2 screenPosition = Camera.main.WorldToScreenPoint(transform.position);

        // Se esce dai bordi dello schermo, si distrugge
        if (screenPosition.x < 0 || screenPosition.x > Screen.width ||
            screenPosition.y < 0 || screenPosition.y > Screen.height)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Il Player si accorge da solo di essere stato colpito (tramite il tag "EnemyBullet"),
        // ma noi vogliamo che anche il proiettile sparisca dopo l'impatto,
        // altrimenti continuerebbe a volare attraversando lo scafo!

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Asteroid"))
        {
            Destroy(gameObject);
        }
    }
}