using UnityEngine;
using UnityEngine.InputSystem;

public class MovPlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private float desfaseX = 0.5f; 

    private Rigidbody2D rb;
    private Animator anim; 
    private float horizontalInput;
    private bool estaEnElSuelo;
    private bool mirandoDerecha = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
    }

    void Update()
    {
        estaEnElSuelo = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            horizontalInput = 0;
            if (keyboard.aKey.isPressed) horizontalInput = -1;
            if (keyboard.dKey.isPressed) horizontalInput = 1;

            if (keyboard.spaceKey.wasPressedThisFrame && estaEnElSuelo)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }

            if (keyboard.qKey.wasPressedThisFrame)
            {
                anim.SetTrigger("drawGun");   
                anim.SetBool("hasGun", true);  
                anim.SetBool("hasKnife", false);
            }
            else if (keyboard.eKey.wasPressedThisFrame)
            {
                anim.SetTrigger("drawKnife"); 
                anim.SetBool("hasGun", false);
                anim.SetBool("hasKnife", true); 
            }
            
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        anim.SetBool("isRunning", horizontalInput != 0);

        if (horizontalInput > 0 && !mirandoDerecha)
        {
            Voltear(true);
        }
        else if (horizontalInput < 0 && mirandoDerecha)
        {
            Voltear(false);
        }
    }

    void Voltear(bool haciaDerecha)
    {
        mirandoDerecha = haciaDerecha;
        transform.localScale = new Vector3(haciaDerecha ? Mathf.Abs(transform.localScale.x) : -Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        float direccion = haciaDerecha ? 1f : -1f;
        transform.position = new Vector3(transform.position.x + (desfaseX * direccion), transform.position.y, transform.position.z);
    }
}