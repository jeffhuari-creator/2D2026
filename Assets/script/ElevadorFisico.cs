using UnityEngine;

public class ElevadorFisico : MonoBehaviour
{
    private Rigidbody2D rbJugador;
    private bool jugadorEncima = false;

    private Vector2 posicionPrevia;

    void Start()
    {
        posicionPrevia = transform.position;
    }

    void FixedUpdate()
    {
        Vector2 posicionActual = transform.position;
        Vector2 desplazamientoElevador = posicionActual - posicionPrevia;
        posicionPrevia = posicionActual;

        if (jugadorEncima && rbJugador != null)
        {
            Vector2 nuevaPosicion = rbJugador.position + desplazamientoElevador;
            
            nuevaPosicion.x += rbJugador.linearVelocity.x * Time.fixedDeltaTime;

            if (rbJugador.linearVelocity.y > 0.1f)
            {
                nuevaPosicion.y += rbJugador.linearVelocity.y * Time.fixedDeltaTime;
            }

            rbJugador.MovePosition(nuevaPosicion);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            rbJugador = collision.gameObject.GetComponent<Rigidbody2D>();
            jugadorEncima = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            rbJugador = null;
            jugadorEncima = false;
        }
    }
}