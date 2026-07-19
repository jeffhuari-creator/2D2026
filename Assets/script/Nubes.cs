using UnityEngine;

public class Nubes : MonoBehaviour
{
    private Transform camara;
    private float anchoNube;

    public float velocidad = 0.5f;

    void Start()
    {
        if (camara == null)
            camara = Camera.main.transform;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            anchoNube = spriteRenderer.bounds.size.x;
        }
        else
        {
            anchoNube = 25f; 
        }
    }

    void Update()
    {
        transform.position += Vector3.left * velocidad * Time.deltaTime;

        float bordeDerechoNube = transform.position.x + (anchoNube / 2f);
        
        float limiteIzquierdoPantalla = camara.position.x - (anchoNube / 2f);

        if (bordeDerechoNube < limiteIzquierdoPantalla)
        {
            transform.position = new Vector3(
                transform.position.x + (anchoNube * 2f), 
                transform.position.y,
                transform.position.z
            );
        }
    }
}