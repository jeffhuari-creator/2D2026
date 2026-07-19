using UnityEngine;

public class Madera : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        rb.bodyType = RigidbodyType2D.Static; 
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            Invoke("Caer", 0.5f); 
        }
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Enemigo")) {
            anim.SetTrigger("incinerar");

            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0.1f;
            // ------------------------------------------------

            Invoke("HacerInvisible" , 1.2f);
            GetComponent<RespawnMadera>().Iniciar();
        }
    }

    void Caer() {
        rb.bodyType = RigidbodyType2D.Dynamic; 
        rb.gravityScale = 1f;
    }

    void HacerInvisible() {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }
}