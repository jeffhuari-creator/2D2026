using UnityEngine;

public class PuntoDebil : MonoBehaviour
{
    public VidaEnemigo vidaPadre; 
    public int multiplicadorCritico = 3; 

    public void RecibirDanioEnOjo(int danio)
    {
        vidaPadre.RecibirDanio(danio * multiplicadorCritico);
    }
}