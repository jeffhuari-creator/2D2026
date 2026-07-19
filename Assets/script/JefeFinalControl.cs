using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class JefeFinalControl : MonoBehaviour
{
    private Animator anim;
    private Transform playerTransform;

    public JefeFinalGestion gestion; 
    public GameObject contenedorBarrasUI;

    public GameObject balaMetralletaPrefab;
    public Transform puntoDisparoMetralleta;
    public GameObject balaCabezaPrefab;
    public Transform puntoDisparoCabeza;
    public AudioClip clipAtaque1;
    public AudioClip clipAtaque3;

    private bool jugadorEnRango = false;
    private bool estaAtacando = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (contenedorBarrasUI != null) contenedorBarrasUI.SetActive(false);
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        StartCoroutine(CicloDeAtaquesBasicos());
    }

    void Update()
    {
        if (anim != null)
        {
            if (anim.GetCurrentAnimatorStateInfo(0).IsName("JefeFinalIdle"))
            {
                anim.SetInteger("EstadoAtaque", 0);
                estaAtacando = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorEnRango = true;
            if (contenedorBarrasUI != null) contenedorBarrasUI.SetActive(true);
            if (gestion != null) gestion.ActivarCombate();
        }
    }

    void OnTriggerExit2D(Collider2D collision) { }

    public void EjecutarMuerte()
    {
        StopAllCoroutines();
        if (anim != null) anim.SetTrigger("Muerte");
        StartCoroutine(EsperaYCambiarEscena(3.0f)); 
    }

    IEnumerator EsperaYCambiarEscena(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        SceneManager.LoadScene("EscenaVictoria"); 
    }

    IEnumerator CicloDeAtaquesBasicos()
    {
        while (true)
        {
            if (!estaAtacando && jugadorEnRango)
            {
                int idAtaque;
                if (gestion != null && gestion.combustibleActual >= gestion.combustibleMaximo)
                {
                    idAtaque = 2;
                }
                else
                {
                    idAtaque = (Random.value > 0.5f) ? 1 : 3;
                }
                
                yield return StartCoroutine(LanzarAtaque(idAtaque));
                
                if (idAtaque == 2 && gestion != null)
                {
                    gestion.combustibleActual = 0f;
                }
                
                yield return new WaitForSeconds(1.0f);
            }
            yield return null;
        }
    }

    IEnumerator LanzarAtaque(int id)
    {
        estaAtacando = true;

        if (id == 1 && clipAtaque1 != null)
        {
            AudioSource.PlayClipAtPoint(clipAtaque1, transform.position);
        }
        else if (id == 3 && clipAtaque3 != null)
        {
            AudioSource.PlayClipAtPoint(clipAtaque3, transform.position);
        }

        if (anim != null) anim.SetInteger("EstadoAtaque", id);
        
        yield return new WaitForSeconds(1.9f);
        
        if (anim != null) 
        {
            anim.SetInteger("EstadoAtaque", 0);
            anim.Play("JefeFinalIdle");
        }
        estaAtacando = false;
    }

    public void DispararMetralleta() => StartCoroutine(RafagaDeBalas(puntoDisparoMetralleta, balaMetralletaPrefab));
    public void DispararCabeza() => EjecutarDisparo(puntoDisparoCabeza, balaCabezaPrefab);

    private IEnumerator RafagaDeBalas(Transform punto, GameObject prefab) {
        for (int i = 0; i < 5; i++) {
            EjecutarDisparo(punto, prefab);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void EjecutarDisparo(Transform punto, GameObject prefab) {
        if (punto == null || prefab == null || playerTransform == null) return;

        Vector3 objetivo = playerTransform.position;
        if (punto == puntoDisparoCabeza) {
            objetivo.y -= 0.8f;
        }

        GameObject b = Instantiate(prefab, punto.position, Quaternion.identity);
        Vector2 dir = ((Vector2)objetivo - (Vector2)punto.position).normalized;
        b.GetComponent<Rigidbody2D>().linearVelocity = dir * 12f;
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        b.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
    }
}