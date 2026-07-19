using UnityEngine;

public class MuertePlayer : MonoBehaviour
{
    private bool estaMuerto = false;
    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaMuerto) return;

        if (collision.gameObject.CompareTag("Enemigo") || collision.gameObject.CompareTag("hazard"))
        {
            Morir();
        }
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (estaMuerto) return;

        if (other.CompareTag("Enemigo") || other.CompareTag("hazard"))
        {
            Morir();
        }
    }

    void Morir()
{
    estaMuerto = true;

    if (anim != null)
    {
        anim.SetTrigger("morir"); 
    }

    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    if (GetComponent<MovPlayer>() != null)
    {
        GetComponent<MovPlayer>().enabled = false; 
    }

    StartCoroutine(EsperarYReiniciar(2f));
}

System.Collections.IEnumerator EsperarYReiniciar(float tiempo)
{
    yield return new WaitForSeconds(tiempo);
    UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
    );
}
}