using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteEscena = "NombreDeTuEscena2";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (VidaEnemigo.jefeDerrotado)
            {
                SceneManager.LoadScene(nombreSiguienteEscena);
            }
           
        }
    }
}