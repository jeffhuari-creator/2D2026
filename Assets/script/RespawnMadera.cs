using UnityEngine;

public class RespawnMadera : MonoBehaviour
{
  private Vector3 pos;
    private Rigidbody2D rb;

    void Start() {
        pos = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    public void Iniciar() {
        Invoke("Reset", 2f);
    }

    void Reset() {
    transform.position = pos;
    
    rb.bodyType = RigidbodyType2D.Dynamic; 
    
    rb.linearVelocity = Vector2.zero;
    rb.angularVelocity = 0f;
    
    rb.bodyType = RigidbodyType2D.Static; 

    GetComponent<SpriteRenderer>().enabled = true;
    GetComponent<Collider2D>().enabled = true;
    GetComponent<Animator>().Rebind();
    }
}