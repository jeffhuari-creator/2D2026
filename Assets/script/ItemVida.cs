using UnityEngine;

public class ItemVida : MonoBehaviour
{
    public AudioClip clipVida;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(clipVida, transform.position);

            GameManager.instance.RecuperarVida();
            
            Destroy(gameObject);
        }
    }
}