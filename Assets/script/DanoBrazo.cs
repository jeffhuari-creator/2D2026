using UnityEngine;

public class DanoBrazo : MonoBehaviour
{
    public int dano = 20;
    public float delayEntreGolpes = 1.0f;

    private float tiempoUltimoGolpe = 0f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Time.time >= tiempoUltimoGolpe + delayEntreGolpes)
        {
            VidaJugador vida = collision.GetComponentInParent<VidaJugador>();
            
            if (vida != null)
            {
                vida.RecibirDanio(dano);
                tiempoUltimoGolpe = Time.time;
            }
        }
    }
}