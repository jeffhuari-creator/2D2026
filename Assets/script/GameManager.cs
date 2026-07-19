using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int muertes = 0;
    public int limiteMuertes = 5;
    public delegate void CambioDeVidas(int vidasRestantes);
    public static event CambioDeVidas OnCambioDeVidas;

    void Awake()
    {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (OnCambioDeVidas != null) OnCambioDeVidas(limiteMuertes - muertes);
    }

    public void RegistrarMuerte()
    {
        muertes++;
        
        if (OnCambioDeVidas != null) OnCambioDeVidas(limiteMuertes - muertes);

        if (muertes >= limiteMuertes)
        {
            SceneManager.LoadScene("GameOver"); 
        }
    }

    public void ReiniciarContador()
    {
        muertes = 0;
        if (OnCambioDeVidas != null) OnCambioDeVidas(limiteMuertes);
    }
    public void RecuperarVida()
    {
        if (muertes > 0)
        {
            muertes--;
            if (OnCambioDeVidas != null) 
            {
                OnCambioDeVidas(limiteMuertes - muertes);
            }
        }
    }
}