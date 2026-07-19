using UnityEngine;
using UnityEngine.UI;

public class EscudoJugador : MonoBehaviour
{
    public SpriteRenderer visualEscudo; 
    public CircleCollider2D colliderEscudo; 
    public VidaJugador scriptVidaJugador; 
    public Image iconoBaseUI;
    public Image iconoRecargaUI;
    public float duracionEscudo = 2f;
    public float tiempoRecarga = 5f;
    private bool estaRecargando = false;
    private float tiempoRestante;

    void Start()
    {
        visualEscudo.enabled = false;
        colliderEscudo.enabled = false;
        
        if (iconoRecargaUI != null) iconoRecargaUI.fillAmount = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z) && !estaRecargando)
        {
            ActivarEscudo();
        }

        if (estaRecargando)
        {
            tiempoRestante -= Time.deltaTime;
            
            if (iconoRecargaUI != null) 
                iconoRecargaUI.fillAmount = 1 - (tiempoRestante / tiempoRecarga);
        }
    }

    void ActivarEscudo()
    {
        visualEscudo.enabled = true;
        colliderEscudo.enabled = true;
        scriptVidaJugador.escudoActivo = true;
        
        if (iconoRecargaUI != null) iconoRecargaUI.fillAmount = 0;
        
        Invoke("DesactivarEscudo", duracionEscudo);
    }

    public void DesactivarEscudoPorGolpe()
    {
        CancelInvoke("DesactivarEscudo"); 
        ApagarEscudo();
    }

    void DesactivarEscudo()
    {
        ApagarEscudo();
    }

    void ApagarEscudo()
    {
        visualEscudo.enabled = false;
        colliderEscudo.enabled = false;
        scriptVidaJugador.escudoActivo = false;
        
        estaRecargando = true;
        tiempoRestante = tiempoRecarga;
        Invoke("ResetearRecarga", tiempoRecarga);
    }

    void ResetearRecarga()
    {
        estaRecargando = false;
        if (iconoRecargaUI != null) iconoRecargaUI.fillAmount = 1;
    }
}