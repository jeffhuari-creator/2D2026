using UnityEngine;
using System.Collections;

public class CajaDestructible : MonoBehaviour
{
    [SerializeField] private AudioClip sonidoGolpe;
    [SerializeField] private AudioClip sonidoRompida;
    [SerializeField] private Sprite[] spritesDanoPorGolpe;
    [SerializeField] private Sprite[] spritesAnimacionRompese;
    [SerializeField] private float velocidadAnimacion = 0.05f;

    private SpriteRenderer spriteRenderer;
    private Collider2D colisionadorCaja;
    private int indiceDanoActual = 0;
    private bool yaSeRompio = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colisionadorCaja = GetComponent<Collider2D>();
        if (spritesDanoPorGolpe != null && spritesDanoPorGolpe.Length > 0 && spriteRenderer != null)
            spriteRenderer.sprite = spritesDanoPorGolpe[0];
    }

    public void RecibirDano(int cantidadDano)
    {
        if (yaSeRompio) return;
        if (sonidoGolpe != null) AudioSource.PlayClipAtPoint(sonidoGolpe, transform.position);
        indiceDanoActual += cantidadDano;
        if (indiceDanoActual < spritesDanoPorGolpe.Length)
        {
            if (spriteRenderer != null) spriteRenderer.sprite = spritesDanoPorGolpe[indiceDanoActual];
        }
        else { StartCoroutine(AnimacionRompese()); }
    }

    IEnumerator AnimacionRompese()
    {
        yaSeRompio = true;
        if (sonidoRompida != null) AudioSource.PlayClipAtPoint(sonidoRompida, transform.position);
        if (colisionadorCaja != null) colisionadorCaja.enabled = false;
        if (spritesAnimacionRompese != null && spritesAnimacionRompese.Length > 0 && spriteRenderer != null)
        {
            for (int i = 0; i < spritesAnimacionRompese.Length; i++)
            {
                spriteRenderer.sprite = spritesAnimacionRompese[i];
                yield return new WaitForSeconds(velocidadAnimacion);
            }
        }
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        gameObject.SetActive(false);
    }

    public void ResetearCaja()
    {
        yaSeRompio = false;
        indiceDanoActual = 0;
        gameObject.SetActive(true);
        if (colisionadorCaja != null) colisionadorCaja.enabled = true;
        if (spriteRenderer != null) { spriteRenderer.enabled = true; spriteRenderer.sprite = spritesDanoPorGolpe[0]; }
    }
}