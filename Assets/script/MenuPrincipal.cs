using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void EmpezarJuego()
    {
        SceneManager.LoadScene("EscenaUno");
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}