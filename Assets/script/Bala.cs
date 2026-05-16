using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] private float tiempoDeVida = 3f;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) 
        {
            return; 
        }

        if (otro.gameObject.name == "topecamara")
        {
            return;
        }

        if (otro.CompareTag("Suelo"))
        {
            Destroy(gameObject);
            return; 
        }

        if (otro.CompareTag("Cilindro"))
        {
            Destroy(gameObject);
            return;
        }
    }
}