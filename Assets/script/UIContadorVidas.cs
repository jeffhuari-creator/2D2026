using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Necesario para detectar cambios de escena

public class UIContadorVidas : MonoBehaviour
{
    private Text textoVidas;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameManager.OnCambioDeVidas += ActualizarUI;
        
        BuscarYActualizar();
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameManager.OnCambioDeVidas -= ActualizarUI;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BuscarYActualizar();
    }

    void BuscarYActualizar()
    {
        GameObject obj = GameObject.Find("TextoVida");
        if (obj != null)
        {
            textoVidas = obj.GetComponent<Text>();
            if (GameManager.instance != null)
            {
                ActualizarUI(GameManager.instance.limiteMuertes - GameManager.instance.muertes);
            }
        }
    }

    void ActualizarUI(int vidas)
    {
        if (textoVidas == null)
        {
            GameObject obj = GameObject.Find("TextoVida");
            if (obj != null) textoVidas = obj.GetComponent<Text>();
        }

        if (textoVidas != null)
        {
            textoVidas.text = "x " + vidas;
        }
    }
}