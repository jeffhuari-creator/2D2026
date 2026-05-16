using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform camara;
    public float velocidadParallax = 0.5f;
    public Transform segmento1;
    public Transform segmento2;

    private float anchoSegmento;
    private Vector3 ultimaPosicionCamara;

    void Start()
    {
        if (camara == null)
            camara = Camera.main.transform;

        SpriteRenderer sr = segmento1.GetComponent<SpriteRenderer>();
        anchoSegmento = sr.bounds.size.x;

        ultimaPosicionCamara = camara.position;
    }

    void Update()
    {
        MoverParallax();
        ReciclarSegmentos();

        ultimaPosicionCamara = camara.position;
    }

    void MoverParallax()
    {
        float deltaX = camara.position.x - ultimaPosicionCamara.x;

        transform.position += Vector3.right * (deltaX * velocidadParallax);
    }

    void ReciclarSegmentos()
    {
        Transform izquierda;
        Transform derecha;

        if (segmento1.position.x < segmento2.position.x)
        {
            izquierda = segmento1;
            derecha = segmento2;
        }
        else
        {
            izquierda = segmento2;
            derecha = segmento1;
        }

        if (camara.position.x - izquierda.position.x > anchoSegmento)
        {
            izquierda.position = new Vector3(
                derecha.position.x + anchoSegmento,
                izquierda.position.y,
                izquierda.position.z
            );
        }
    }
}
  