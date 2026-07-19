using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panelMenuPrincipal;
    public GameObject panelInstrucciones;

    public void EmpezarJuego()
    {
        if (GameManager.instance != null) GameManager.instance.ReiniciarContador();
        SceneManager.LoadScene("EscenaUno");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void AbrirInstrucciones()
    {
        if(panelInstrucciones != null) panelInstrucciones.SetActive(true);
        if(panelMenuPrincipal != null) panelMenuPrincipal.SetActive(false);
    }

    public void CerrarInstrucciones()
    {
        if(panelInstrucciones != null) panelInstrucciones.SetActive(false);
        if(panelMenuPrincipal != null) panelMenuPrincipal.SetActive(true);
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}