using UnityEngine;
using TMPro;

public class CompanionController : MonoBehaviour
{
    public GameObject objetoCompañero;
    public GameObject globoDialogo;
    public Animator anim;
    public TMP_Text textoDisplay;
    public AudioClip sonidoAparicion;

    public float tiempoDeVisualizacion = 4f;

    void Start()
    {
        if (objetoCompañero) objetoCompañero.SetActive(false);
        if (globoDialogo) globoDialogo.SetActive(false);
    }

    public void MostrarConsejo(string mensaje, Transform posicionPlayer)
    {
        transform.position = posicionPlayer.position + new Vector3(1f, 0.1f, 0);
        
        if (sonidoAparicion != null)
        {
            AudioSource.PlayClipAtPoint(sonidoAparicion, transform.position);
        }
        // --------------------------------
        
        if (objetoCompañero) objetoCompañero.SetActive(true);
        if (globoDialogo) globoDialogo.SetActive(true);
        
        if (textoDisplay) textoDisplay.text = mensaje;
        if (anim) anim.SetTrigger("Hablar");

        CancelInvoke("Ocultar");
        Invoke("Ocultar", tiempoDeVisualizacion);
    }

    void Ocultar()
    {
        if (objetoCompañero) objetoCompañero.SetActive(false);
        if (globoDialogo) globoDialogo.SetActive(false);
    }
}