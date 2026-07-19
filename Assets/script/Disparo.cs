using UnityEngine;
using UnityEngine.InputSystem;

public class Disparo : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        
        if (keyboard == null || mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasGun") && keyboard.rKey.isPressed)
        {
            anim.SetTrigger("shootUp");
        }
        
        else if (mouse.leftButton.wasPressedThisFrame && anim.GetBool("hasGun") && !keyboard.rKey.isPressed)
        {
            anim.SetTrigger("shoot");
        }
    }
}