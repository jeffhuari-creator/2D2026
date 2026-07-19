using UnityEngine;
using System.Collections; // <-- Esta línea soluciona el error CS0246

public class DañoContinuo : MonoBehaviour
{
    public float tiempoEncendido = 2.0f;
    public float tiempoApagado = 2.0f;
    public int dañoAlJugador = 20;
    public float frecuenciaDano = 1.0f;
    public ParticleSystem chispas; 
    
    private BoxCollider2D triggerDano;
    private bool estaEncendido = false;
    private float tiempoUltimoDano = 0f;

    void Awake()
    {
        BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();
        
        foreach (var col in colliders)
        {
            if (col.isTrigger)
            {
                triggerDano = col;
                break;
            }
        }

    }

    void Start()
    {
        StartCoroutine(CicloCorriente());
    }

    IEnumerator CicloCorriente()
    {
        while (true)
        {
            estaEncendido = true;
            if (chispas != null) chispas.Play();
            if (triggerDano != null) triggerDano.enabled = true;
            
            yield return new WaitForSeconds(tiempoEncendido);

            estaEncendido = false;
            if (chispas != null) chispas.Stop();
            if (triggerDano != null) triggerDano.enabled = false;
            
            yield return new WaitForSeconds(tiempoApagado);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (estaEncendido && collision.CompareTag("Player"))
        {
            if (Time.time >= tiempoUltimoDano + frecuenciaDano)
            {
                VidaJugador vida = collision.GetComponentInParent<VidaJugador>();
                if (vida != null)
                {
                    vida.RecibirDanio(dañoAlJugador);
                    tiempoUltimoDano = Time.time;
                }
            }
        }
    }
}