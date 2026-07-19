using UnityEngine;
using System.Collections;

public class ControladorJefe : MonoBehaviour
{
    public Animator anim;
    public PatrullaEnemigo scriptPatrulla;
    public GameObject barraVidaUI;
    
    private bool jugadorEnRango = false;
    private bool estaAtacando = false;
    private int contadorAtaques = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (barraVidaUI != null) barraVidaUI.SetActive(true);
            jugadorEnRango = true;
            scriptPatrulla.estaEnCombate = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorEnRango = false;
            scriptPatrulla.estaEnCombate = false;
        }
    }

    void Update()
    {
        if (jugadorEnRango && !estaAtacando)
        {
            StartCoroutine(SecuenciaDeAtaque());
        }
    }

    IEnumerator SecuenciaDeAtaque()
    {
        estaAtacando = true;

        if (contadorAtaques < 3)
        {
            anim.SetTrigger("GolpeBrazo");
            contadorAtaques++;
        }
        else
        {
            anim.SetTrigger("LanzarRayo");
            contadorAtaques = 0;
        }

        yield return new WaitForSeconds(2.0f);
        estaAtacando = false;
    }

    public void DesactivarInterfaz()
    {
    if (barraVidaUI != null)
    {
        barraVidaUI.SetActive(false);
    }
    StopAllCoroutines(); 
    jugadorEnRango = false;
}
    
}