using UnityEngine;

public class BurbujaAtaque : MonoBehaviour
{
    public float velocidadBala = 8f; 
    private Transform playerTransform;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    public void DispararBurbuja(Transform puntoOrigen, GameObject prefabBurbuja)
    {
        if (puntoOrigen != null && prefabBurbuja != null && playerTransform != null)
        {
            GameObject burbuja = Instantiate(prefabBurbuja, puntoOrigen.position, Quaternion.identity);
            
            Vector2 direccion = (playerTransform.position - puntoOrigen.position).normalized;

            Rigidbody2D rb = burbuja.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = 0f;
                rb.linearVelocity = direccion * velocidadBala;
            }

            float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
            burbuja.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }
}
