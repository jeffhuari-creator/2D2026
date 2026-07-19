using UnityEngine;

public class AreaActivador : MonoBehaviour
{
    public CompanionController compañero;
    
    [TextArea]
    public string mensajeParaMostrar;
    
    private bool yaActivado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !yaActivado)
        {
            compañero.MostrarConsejo(mensajeParaMostrar, collision.transform);
            yaActivado = true;
        }
    }
}