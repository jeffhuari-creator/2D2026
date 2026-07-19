using UnityEngine;
using UnityEngine.UI;

public class JefeFinalGestion : MonoBehaviour
{
    [Header("Configuración de Vida y Combustible")]
    public float vidaMaxima = 1200f;
    private float vidaActual;
    public Image barraVida;
    public Image barraCombustible;
    public float combustibleActual = 0f;
    public float combustibleMaximo = 100f;
    public bool enCombate = false;

    [Header("Configuración de Victoria")]
    public string mensajeVictoria = "¡Lo lograste, felicidades!"; 
    public CompanionController objetoCompañero;
    public JefeFinalControl controlJefe;

    void Start()
    {
        vidaActual = vidaMaxima;
        if (barraVida != null) barraVida.fillAmount = 1.0f;
        if (objetoCompañero != null) objetoCompañero.gameObject.SetActive(false);
    }

    void Update()
    {
        if (enCombate)
        {
            if (combustibleActual < combustibleMaximo)
                combustibleActual += 5f * Time.deltaTime;
            
            if (barraCombustible != null) 
                barraCombustible.fillAmount = Mathf.Clamp01(combustibleActual / combustibleMaximo);
        }
    }

    public void RecibirDanio(int danio)
    {
        vidaActual -= danio;
        if (barraVida != null) barraVida.fillAmount = Mathf.Clamp01(vidaActual / vidaMaxima);

        if (vidaActual <= 0) Morir();
    }

    void Morir()
    {
        if (controlJefe != null) controlJefe.EjecutarMuerte();

        if (objetoCompañero != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                objetoCompañero.MostrarConsejo(mensajeVictoria, player.transform);
            }
        }
    }

    public void ActivarCombate()
    {
        enCombate = true;
        combustibleActual = 0f;
    }
}