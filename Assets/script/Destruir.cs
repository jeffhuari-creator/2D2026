using UnityEngine;

public class Destruir : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprueba si el objeto que tocó tiene el tag "Player"
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}