using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] private float tiempoDeVida = 3f;
    [SerializeField] private int danoBala = 10;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player") || otro.gameObject.name == "topecamara") return;

        PuntoDebil ojoNormal = otro.GetComponent<PuntoDebil>();
        if (ojoNormal != null)
        {
            ojoNormal.RecibirDanioEnOjo(danoBala);
            Destroy(gameObject);
            return;
        }

        PuntoDebilJefe ojito = otro.GetComponent<PuntoDebilJefe>();
        if (ojito != null)
        {
            ojito.RecibirDanioEnOjo(danoBala);
            Destroy(gameObject);
            return;
        }

        if (otro.CompareTag("Suelo") || otro.CompareTag("Cilindro"))
        {
            Destroy(gameObject);
            return;
        }
    }
}