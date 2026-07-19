using UnityEngine;
using UnityEngine.SceneManagement; 

public class Elevador : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteEscena = "NombreDeTuEscena2";

    void OnTriggerEnter2D(Collider2D collision)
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
