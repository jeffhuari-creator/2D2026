using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalNivel : MonoBehaviour
{
    [SerializeField] private Animator animatorFade; 
    
    public string nombreEscenaDestino; 

    [SerializeField] private float tiempoEspera = 2f; 

    private bool activado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !activado)
        {
            if (VidaEnemigo.jefeDerrotado)
            {
                activado = true;
                StartCoroutine(SecuenciaCambioEscena());
            }
            
        }
    }

    private IEnumerator SecuenciaCambioEscena()
    {
        if (animatorFade != null)
        {
            animatorFade.SetTrigger("IniciarFade");
        }

        yield return new WaitForSeconds(tiempoEspera);

        SceneManager.LoadScene(nombreEscenaDestino); 
    }
}