using UnityEngine;

public class ObjetoRompible : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ActivarFisicas()
    {
        if (rb != null && rb.bodyType == RigidbodyType2D.Kinematic)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;

            Destroy(gameObject, 2f); 
        }
    }
}