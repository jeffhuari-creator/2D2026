using UnityEngine;

public class CilindroExplosivo : MonoBehaviour
{
    private Animator anim;
    private bool yaExploto = false;

    [SerializeField] private int vidaMaxima = 10;
    private int vidaActual;

    [SerializeField] private float tiempoParaDestruir = 1.2f; 

    [SerializeField] private float radioExplosion = 3.5f; 
    [SerializeField] private float fuerzaEmpuje = 15f;    
    [SerializeField] private LayerMask capasAfectadas;    
    
    [SerializeField] private float retrasoEmpuje = 0.3f;

    [SerializeField] private string tagBala = "Bala";

    void Start()
    {
        anim = GetComponent<Animator>();
        vidaActual = vidaMaxima;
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
        vidaActual--;
        if (vidaActual <= 0) Explotar();
    }

    void Explotar()
    {
        yaExploto = true;

        if (anim != null)
        {
            anim.SetTrigger("explotar");
        }

        Collider2D miCollider = GetComponent<Collider2D>();
        if (miCollider != null) miCollider.enabled = false;

        Invoke("AplicarOndaExpansiva", retrasoEmpuje);

        Destroy(gameObject, tiempoParaDestruir); 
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