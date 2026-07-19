using UnityEngine;

public class BurbujaLogica : MonoBehaviour
{
    public int daño = 5;

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) 
        {
            sr.color = new Color(Random.value, Random.value, Random.value, 1f);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        VidaJugador vidaScript = collision.GetComponent<VidaJugador>();
        
        if (collision.CompareTag("Player") && vidaScript != null)
        {
            vidaScript.RecibirDanio(daño);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}