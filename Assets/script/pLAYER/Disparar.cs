using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Disparar : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private AudioClip sonidoDisparo;  

    [SerializeField] private GameObject balaPrefab; 
    [SerializeField] private float velocidadBala = 12f;

    [SerializeField] private float tiempoEntreDisparos = 0.5f; 
    private float tiempoSiguienteDisparo = 0f; 
    [SerializeField] private float retrasoBala = 0.15f; 

    [SerializeField] private Transform puntoCentro; 
    [SerializeField] private Transform puntoArriba; 

    [SerializeField] private int municionActual = 10; 
    [SerializeField] private int maxMunicion = 20;
    [SerializeField] private int municionInicial = 10; // Valor al respawnear
    private ControladorUI controladorUI;

    public CompanionController compañero; 
    private bool yaDioConsejo = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        controladorUI = Object.FindFirstObjectByType<ControladorUI>();
        ActualizarInterfaz();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasGun") && !yaDioConsejo && compañero != null)
        {
            compañero.MostrarConsejo("Si te quedas sin munición, rompe las cajas con tu cuchillo.", transform);
            yaDioConsejo = true; 
        }

        float miEscalaX = transform.localScale.x > 0 ? 1f : -1f;

        if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasGun") && Time.time >= tiempoSiguienteDisparo)
        {
            if (municionActual > 0)
            {
                tiempoSiguienteDisparo = Time.time + tiempoEntreDisparos;
                municionActual--; 
                ActualizarInterfaz(); 

                if (keyboard.rKey.isPressed)
                {
                    anim.SetTrigger("shootUp");
                    Vector2 direccionDiagonal = (puntoArriba.position - puntoCentro.position).normalized;
                    StartCoroutine(EsperarYDisparar(puntoArriba, direccionDiagonal));
                }
                else
                {
                    anim.SetTrigger("shoot");
                    StartCoroutine(EsperarYDisparar(puntoCentro, new Vector2(miEscalaX, 0f)));
                }
            }
        }
    }

    IEnumerator EsperarYDisparar(Transform puntoSalida, Vector2 direccion)
    {
        yield return new WaitForSeconds(retrasoBala);
        DispararFisico(puntoSalida, direccion);
    }

    void DispararFisico(Transform puntoSalida, Vector2 direccion)
    {
        if (balaPrefab != null && puntoSalida != null)
        {
            if (audioSource != null && sonidoDisparo != null) audioSource.PlayOneShot(sonidoDisparo);
            float miEscalaX = transform.localScale.x > 0 ? 1f : -1f;
            if (miEscalaX < 0 && direccion.x > 0) direccion.x *= -1f;
            else if (miEscalaX > 0 && direccion.x < 0) direccion.x *= -1f;

            GameObject nuevaBala = Instantiate(balaPrefab, puntoSalida.position, Quaternion.identity);
            if (miEscalaX < 0) nuevaBala.transform.localScale = new Vector3(-1f, 1f, 1f);
            float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
            if (miEscalaX > 0) nuevaBala.transform.rotation = Quaternion.Euler(0f, 0f, angulo - 45f);
            else nuevaBala.transform.rotation = Quaternion.Euler(0f, 0f, angulo - 135f);
            Rigidbody2D rb = nuevaBala.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = direccion * velocidadBala;
        }
    }

    public bool RecogerMunicion(int cantidad)
    {
        if (municionActual >= maxMunicion) return false; 
        municionActual += cantidad; 
        if (municionActual > maxMunicion) municionActual = maxMunicion;
        ActualizarInterfaz();
        return true; 
    }

    public void RecargarAlRespawn()
    {
        municionActual = municionInicial;
        ActualizarInterfaz();
    }

    private void ActualizarInterfaz()
    {
        if (controladorUI != null) controladorUI.ActualizarTextoBalas(municionActual);
    }
}