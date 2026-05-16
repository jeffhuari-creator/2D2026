using UnityEngine;

public class Nubes : MonoBehaviour
{
    public Transform camara;

    public float velocidad = 0.5f;

    public float distanciaReciclaje = 30f;
    public float distanciaReaparicion = 30f;

    void Start()
    {
        if (camara == null)
            camara = Camera.main.transform;
    }

    void Update()
    {
        transform.position += Vector3.left * velocidad * Time.deltaTime;

        if (transform.position.x < camara.position.x - distanciaReciclaje)
        {
            transform.position = new Vector3(
                camara.position.x + distanciaReaparicion,
                transform.position.y,
                transform.position.z
            );
        }
    }
}