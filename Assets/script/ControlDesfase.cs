using UnityEngine;

public class ControlDesfase : MonoBehaviour
{
    [Range(0f, 1f)]
    public float valorDesfase;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.SetFloat("desfase", valorDesfase);
    }
}