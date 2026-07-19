using UnityEngine;

public class Rayo : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<VidaJugador>().RecibirDanio(20); 
            
        }
    }
}