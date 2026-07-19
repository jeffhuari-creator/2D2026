using UnityEngine;
using TMPro;

public class ControladorUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoBalas;

    public void ActualizarTextoBalas(int cantidadBalas)
    {
        if (textoBalas != null)
        {
            textoBalas.text = "= " + cantidadBalas.ToString();
        }
       
    }
}