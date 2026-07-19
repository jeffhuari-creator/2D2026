using UnityEngine;

public class PuntoDebilJefe : MonoBehaviour
{
    public JefeFinalGestion gestionJefe; 
    public int multiplicadorCritico = 3; 
    public void RecibirDanioEnOjo(int danio)
    {
        if (gestionJefe != null)
        {
            gestionJefe.RecibirDanio(danio * multiplicadorCritico);
        }
    }
}