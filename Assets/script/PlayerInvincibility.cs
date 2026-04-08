using UnityEngine;
using System.Collections;

public class PlayerInvincibility : MonoBehaviour
{
    Collider2D col;
    SpriteRenderer sr;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void StartInvincibility(float duration)
    {
        StartCoroutine(Invincibility(duration));
    }

    IEnumerator Invincibility(float duration)
    {
        col.enabled = false;

        float timer = 0f;
        while (timer < duration)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.15f);
            timer += 0.15f;
        }

        sr.enabled = true;
        col.enabled = true;
    }
}