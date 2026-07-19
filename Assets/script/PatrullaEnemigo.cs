using UnityEngine;

public class PatrullaEnemigo : MonoBehaviour
{
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoB;
    private Transform destinoActual;
    [SerializeField] private float velocidadCamina = 2.5f;
    [SerializeField] private float tiempoEspera = 1f;
    private float cronometroEspera;
    private bool estaEsperando = false;
    public bool estaEnCombate = false; // El interruptor para detener la patrulla

    private Animator animator;
    [SerializeField] private string parametroCaminar = "Caminar";

    void Start()
    {
        animator = GetComponent<Animator>();
        if (puntoA != null) destinoActual = puntoA;
    }

    void Update()
    {
        if (estaEnCombate)
        {
            if (animator != null) animator.SetBool(parametroCaminar, false);
            return;
        }

        if (destinoActual == null) return;

        if (estaEsperando)
        {
            CalcularEspera();
        }
        else
        {
            MoverEnemigo();
        }
    }

    void MoverEnemigo()
    {
        if (animator != null) animator.SetBool(parametroCaminar, true);

        Vector2 posicionObjetivo = new Vector2(destinoActual.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, posicionObjetivo, velocidadCamina * Time.deltaTime);

        if (Vector2.Distance(transform.position, posicionObjetivo) < 0.1f)
        {
            estaEsperando = true;
            cronometroEspera = tiempoEspera;
            if (animator != null) animator.SetBool(parametroCaminar, false);
        }
    }

    void CalcularEspera()
    {
        cronometroEspera -= Time.deltaTime;
        if (cronometroEspera <= 0)
        {
            estaEsperando = false;
            destinoActual = (destinoActual == puntoA) ? puntoB : puntoA;
            Girar();
        }
    }

    void Girar()
    {
        float direccionX = destinoActual.position.x - transform.position.x;
        if (direccionX > 0) transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (direccionX < 0) transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
}
