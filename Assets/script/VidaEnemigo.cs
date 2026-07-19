using UnityEngine;
using UnityEngine.UI;

public class VidaEnemigo : MonoBehaviour
{
    public static bool jefeDerrotado = false; 

    public int vidaMaxima = 100;
    public int vidaActual;
    public Image barraVidaRelleno; 
    public CompanionController compañero;
    public ControladorJefe controladorJefe; // Arrastra el script del controlador aquí en el Inspector

    public string mensajeVictoria = "¡Lo derrotaste!";

    void Start()
    {
        vidaActual = vidaMaxima;
        jefeDerrotado = false; 
        if (barraVidaRelleno != null)
    {
        barraVidaRelleno.fillAmount = 1.0f; 
    }
    }

    public void RecibirDanio(int danio)
    {
        vidaActual -= danio;
        
        if (barraVidaRelleno != null)
        {
            barraVidaRelleno.fillAmount = (float)vidaActual / vidaMaxima;
        }

        if (vidaActual <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        jefeDerrotado = true; 

        if (controladorJefe != null)
        {
            controladorJefe.DesactivarInterfaz();
        }

        if (compañero != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                compañero.MostrarConsejo(mensajeVictoria, player.transform);
            }
        }

        Destroy(gameObject);  
    }
}