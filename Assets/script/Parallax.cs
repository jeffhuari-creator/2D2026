using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform camara;
    [Range(0f, 1f)] public float velocidadParallaxX = 0.7f;
    [Range(0f, 1f)] public float velocidadParallaxY = 0.1f; 

    public Transform segmentoIzquierdo;
    public Transform segmentoCentro;
    public Transform segmentoDerecho;

    private float anchoSegmento;
    private Vector3 posicionInicialFondo;

    void Start()
    {
        if (camara == null) camara = Camera.main.transform;
        posicionInicialFondo = transform.position;

        SpriteRenderer sr = segmentoCentro.GetComponent<SpriteRenderer>();
        if (sr != null) anchoSegmento = sr.bounds.size.x;
    }

    void LateUpdate()
    {
        float distanciaX = camara.position.x * velocidadParallaxX;
        float distanciaY = camara.position.y * velocidadParallaxY;
        transform.position = new Vector3(posicionInicialFondo.x + distanciaX, posicionInicialFondo.y + distanciaY, transform.position.z);

        float camX = camara.position.x;

        if (camX > segmentoCentro.position.x + (anchoSegmento / 2))
        {
            segmentoIzquierdo.position = new Vector3(segmentoDerecho.position.x + anchoSegmento, segmentoIzquierdo.position.y, segmentoIzquierdo.position.z);
            
            Transform temp = segmentoIzquierdo;
            segmentoIzquierdo = segmentoCentro;
            segmentoCentro = segmentoDerecho;
            segmentoDerecho = temp;
        }

        else if (camX < segmentoCentro.position.x - (anchoSegmento / 2))
        {
            segmentoDerecho.position = new Vector3(segmentoIzquierdo.position.x - anchoSegmento, segmentoDerecho.position.y, segmentoDerecho.position.z);
            
            Transform temp = segmentoDerecho;
            segmentoDerecho = segmentoCentro;
            segmentoCentro = segmentoIzquierdo;
            segmentoIzquierdo = temp;
        }
    }
}