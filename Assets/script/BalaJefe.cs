using UnityEngine;

public class BalaJefe : MonoBehaviour
{
    public int daño; 
    public float velocidad = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * velocidad; 
        
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        VidaJugador vidaScript = collision.GetComponent<VidaJugador>();
        if (vidaScript != null)
        {
            vidaScript.RecibirDanio(daño);
            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}