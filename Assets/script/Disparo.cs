using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Disparo : MonoBehaviour
{
    private Animator anim;

    [SerializeField] private GameObject balaPrefab; 
    [SerializeField] private float velocidadBala = 12f;
    
    [SerializeField] private float retrasoBala = 0.15f; 

    [SerializeField] private Transform puntoCentro; 
    [SerializeField] private Transform puntoArriba; 

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        
        if (keyboard == null || mouse == null) return;

        float miEscalaX = transform.localScale.x > 0 ? 1f : -1f;

        if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasGun") && keyboard.rKey.isPressed)
        {
            anim.SetTrigger("shootUp");

            Vector2 direccionDiagonal = (puntoArriba.position - puntoCentro.position).normalized;
            
            StartCoroutine(EsperarYDisparar(puntoArriba, direccionDiagonal));
        }
        
        else if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasGun") && !keyboard.rKey.isPressed)
        {
            anim.SetTrigger("shoot");
            
            StartCoroutine(EsperarYDisparar(puntoCentro, new Vector2(miEscalaX, 0f)));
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
            float miEscalaX = transform.localScale.x > 0 ? 1f : -1f;

            if (miEscalaX < 0 && direccion.x > 0)
            {
                direccion.x *= -1f;
            }
            else if (miEscalaX > 0 && direccion.x < 0)
            {
                direccion.x *= -1f;
            }

            GameObject nuevaBala = Instantiate(balaPrefab, puntoSalida.position, Quaternion.identity);
            
            if (miEscalaX < 0)
            {
                nuevaBala.transform.localScale = new Vector3(-1f, 1f, 1f);
            }

            float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

            if (miEscalaX > 0)
            {
                nuevaBala.transform.rotation = Quaternion.Euler(0f, 0f, angulo - 45f);
            }
            else
            {
                nuevaBala.transform.rotation = Quaternion.Euler(0f, 0f, angulo - 135f);
            }

            Rigidbody2D rb = nuevaBala.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direccion * velocidadBala;
            }
        }
    }
}