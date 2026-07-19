using UnityEngine;

public class Burguer : MonoBehaviour
{
    public int cantidadRecuperada = 20;
    [SerializeField] private AudioClip clipAudioComida; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            VidaJugador vida = collision.GetComponent<VidaJugador>();
            
            if (vida != null)
            {
                if (clipAudioComida != null)
                {
                    AudioSource.PlayClipAtPoint(clipAudioComida, transform.position);
                }

                vida.RecuperarVida(cantidadRecuperada);
                Destroy(gameObject);
            }
        }
    }
}