using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class AtaqueCuchillo : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private Transform puntoCuchillo;
    [SerializeField] private float rangoCuchillo = 0.6f;
    [SerializeField] private int danoCuchillo = 1;
    [SerializeField] private float retrasoGolpe = 0.15f; 
    [SerializeField] private float tiempoEntreCuchillazos = 0.6f;
    private float tiempoSiguienteCuchillazo = 0f; 

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasKnife") && Time.time >= tiempoSiguienteCuchillazo)
        {
            tiempoSiguienteCuchillazo = Time.time + tiempoEntreCuchillazos;

            if (anim != null)
            {
                anim.SetTrigger("cuchillazo"); 
            }

            StartCoroutine(EsperarEImpactar());
        }
    }

    IEnumerator EsperarEImpactar()
    {
        yield return new WaitForSeconds(retrasoGolpe);

        Collider2D[] objetosGolpeados = Physics2D.OverlapCircleAll(puntoCuchillo.position, rangoCuchillo);

        foreach (Collider2D colision in objetosGolpeados)
        {
            if (colision.CompareTag("Destructible"))
            {
                CajaDestructible caja = colision.GetComponent<CajaDestructible>();
                
                if (caja != null)
                {
                    caja.RecibirDano(danoCuchillo);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (puntoCuchillo == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(puntoCuchillo.position, rangoCuchillo);
    }
}