using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class VidaJugador : MonoBehaviour
{
    public int vidaActual = 100;
    public int vidaMaxima = 100;
    public EscudoJugador scriptEscudo;
    public Image barraVidaRelleno; 
    public Transform puntoDeSpawn;
    public CompanionController compañero; 
    public string mensajeHamburguesa = "¡Estás muy herido! Busca una hamburguesa.";
    public Disparar scriptDisparar; 
    public bool escudoActivo = false;
    private bool estaMuriendo = false; 
    private bool esInvulnerable = false;

    void Start()
    {
        ActualizarBarraVisual();
    }

    public void RecuperarVida(int cantidad)
    {
        vidaActual += cantidad;
        if (vidaActual > vidaMaxima) vidaActual = vidaMaxima;
        ActualizarBarraVisual();
    }

    public void RecibirDanio(int cantidad)
    {
        if (estaMuriendo || esInvulnerable) return; 

        if (escudoActivo)
        {
            StartCoroutine(ActivarInvulnerabilidad(1.0f)); 
            
            if (scriptEscudo != null) scriptEscudo.DesactivarEscudoPorGolpe();
            return; 
        }

        StartCoroutine(ActivarInvulnerabilidad(1.0f));

        vidaActual -= cantidad;
        
        if (vidaActual <= 50 && compañero != null)
            compañero.MostrarConsejo(mensajeHamburguesa, transform);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
        }

        if (vidaActual <= 0) 
        {
            estaMuriendo = true;
            StartCoroutine(SecuenciaDeMuerte());
        }
        else 
        {
            ActualizarBarraVisual();
        }
    }

    private IEnumerator ActivarInvulnerabilidad(float tiempo)
    {
        esInvulnerable = true;
        yield return new WaitForSeconds(tiempo);
        esInvulnerable = false;
    }

    private IEnumerator SecuenciaDeMuerte()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null) 
        {
            anim.SetTrigger("Muerte");
        }

        yield return new WaitForSeconds(2f); 

        if (GameManager.instance != null)
        {
            GameManager.instance.RegistrarMuerte();
        }

        ResetearJugador();
        estaMuriendo = false; 
    }

    public void ActualizarBarraVisual()
    {
        if (barraVidaRelleno != null)
            barraVidaRelleno.fillAmount = (float)vidaActual / vidaMaxima;
    }

    public void ResetearJugador()
    {
        if (puntoDeSpawn != null) transform.position = puntoDeSpawn.position;
        vidaActual = vidaMaxima;
        ActualizarBarraVisual();
        
        if (scriptDisparar != null) scriptDisparar.RecargarAlRespawn();
        
        GestorJuego gestor = FindObjectOfType<GestorJuego>();
        if (gestor != null)
        {
            gestor.ResetearEscena();
        }

        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("hasGun", false);
            anim.SetBool("hasKnife", false);
            anim.Play("idleJugador", 0, 0f);
        }
    }
}