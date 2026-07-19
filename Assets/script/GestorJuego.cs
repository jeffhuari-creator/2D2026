using UnityEngine;

public class GestorJuego : MonoBehaviour
{
    public void ResetearEscena()
    {
        ItemMunicion[] todasLasMuniciones = Resources.FindObjectsOfTypeAll<ItemMunicion>();
        foreach (var m in todasLasMuniciones) m.gameObject.SetActive(true);

        CajaDestructible[] todasLasCajas = Resources.FindObjectsOfTypeAll<CajaDestructible>();
        foreach (var c in todasLasCajas) c.ResetearCaja();
    }
}