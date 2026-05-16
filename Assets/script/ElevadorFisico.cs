using UnityEngine;

public class ElevadorFisico : MonoBehaviour
{
    private Rigidbody2D rbJugador;
    private bool jugadorEncima = false;

    private Vector2 posicionPrevia;
    private Vector2 velocidadCalculada;

    void Start()
    {
        posicionPrevia = transform.position;
    }

    void FixedUpdate()
    {
        Vector2 posicionActual = transform.position;
        // Calculamos cuánto se movió el elevador en este frame exacto
        Vector2 desplazamientoElevador = posicionActual - posicionPrevia;
        posicionPrevia = posicionActual;

        if (jugadorEncima && rbJugador != null)
        {
            // Mover la posición física del jugador sumándole exactamente lo que se desplazó el elevador
            Vector2 nuevaPosicion = rbJugador.position + desplazamientoElevador;
            
            // Esto permite que el jugador se siga moviendo a los lados con sus propias teclas estando arriba
            nuevaPosicion.x += rbJugador.linearVelocity.x * Time.fixedDeltaTime;

            rbJugador.MovePosition(nuevaPosicion);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // IMPORTANTE: Asegúrate de que el objeto padre con escala (player1 (1)) tenga el Tag "Player"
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