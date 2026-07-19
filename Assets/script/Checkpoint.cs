using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            VidaJugador vidaJugador = other.GetComponent<VidaJugador>();
            
            if (vidaJugador != null)
            {
                vidaJugador.puntoDeSpawn = this.transform;
            }
        }
    }
}