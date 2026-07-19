using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CilindroExplosivo : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private bool yaExploto = false;

    private int vidaMaxima;
    private int vidaActual;

    [SerializeField] private Sprite[] spritesDanoPorBala; 
    [SerializeField] private Sprite[] spritesAnimacionExplosion; 
    [SerializeField] private float velocidadAnimacion = 0.05f;
    [SerializeField] private float velocidadTambaleo = 25f;
    [SerializeField] private float intensidadTambaleo = 6f;
    private Quaternion rotacionInicial;
    private float tiempoInicioTambaleo;
    private bool comenzoATambalear = false;

    [SerializeField] private float tiempoParaDestruir = 0.8f; 
    [SerializeField] private float radioExplosion = 3.5f; 
    [SerializeField] private float fuerzaEmpuje = 5f;    
    [SerializeField] private LayerMask capasAfectadas;    
    [SerializeField] private float retrasoEmpuje = 0.2f;

    [SerializeField] private string tagBala = "Bala";
    [SerializeField] private AudioClip sonidoExplosion;

    private CinemachineImpulseSource impulseSource;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        rotacionInicial = transform.rotation; 

        if (spritesDanoPorBala == null || spritesDanoPorBala.Length == 0)
        {
            vidaMaxima = 1;
        }
        else
        {
            vidaMaxima = spritesDanoPorBala.Length;
        }

        vidaActual = vidaMaxima;
        ActualizarSpriteDano();
    }

    void Update()
    {
        if (vidaActual < vidaMaxima && !yaExploto)
        {
            AplicarTambaleo();
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag(tagBala)) RecibirDano();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(tagBala)) RecibirDano();
    }

    void RecibirDano()
    {
        if (yaExploto) return;
        
        if (!comenzoATambalear)
        {
            comenzoATambalear = true;
            tiempoInicioTambaleo = Time.time;
        }

        vidaActual--;

        if (vidaActual <= 0)
        {
            Explotar();
        }
        else
        {
            ActualizarSpriteDano();
        }
    }

    void AplicarTambaleo()
    {
        float tiempoTranscurrido = Time.time - tiempoInicioTambaleo;
        float angulo = Mathf.Sin(tiempoTranscurrido * velocidadTambaleo) * intensidadTambaleo;
        transform.rotation = rotacionInicial * Quaternion.Euler(0, 0, angulo);
    }

    void ActualizarSpriteDano()
    {
        if (spriteRenderer == null || spritesDanoPorBala == null || spritesDanoPorBala.Length == 0) return;

        int indice = (vidaMaxima - vidaActual);
        indice = Mathf.Clamp(indice, 0, spritesDanoPorBala.Length - 1);
        spriteRenderer.sprite = spritesDanoPorBala[indice];
    }

    void Explotar()
{
    yaExploto = true;
    transform.rotation = rotacionInicial;

    if (sonidoExplosion != null)
    {
        AudioSource.PlayClipAtPoint(sonidoExplosion, transform.position);
    }
    // ----------------------------------------------

    Collider2D miCollider = GetComponent<Collider2D>();
    if (miCollider != null) miCollider.enabled = false;

    if (impulseSource != null)
    {
        impulseSource.GenerateImpulse(); 
    }

    StartCoroutine(AnimarExplosion());
    Invoke("AplicarOndaExpansiva", retrasoEmpuje);
    Destroy(gameObject, tiempoParaDestruir); 
}

    IEnumerator AnimarExplosion()
    {
        if (spritesAnimacionExplosion != null && spritesAnimacionExplosion.Length > 0)
        {
            foreach (Sprite frame in spritesAnimacionExplosion)
            {
                spriteRenderer.sprite = frame;
                yield return new WaitForSeconds(velocidadAnimacion);
            }
        }
    }

    void AplicarOndaExpansiva()
    {
        Collider2D[] objetosCercanos = Physics2D.OverlapCircleAll(transform.position, radioExplosion, capasAfectadas);

        foreach (Collider2D obj in objetosCercanos)
        {
            ObjetoRompible rompible = obj.GetComponent<ObjetoRompible>();
            if (rompible != null) rompible.ActivarFisicas();

            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direccion = (obj.transform.position - transform.position).normalized;
                direccion.y += 0.3f; 
                rb.AddForce(direccion.normalized * fuerzaEmpuje, ForceMode2D.Impulse);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioExplosion);
    }
}