using UnityEngine;

public class ItemMunicion : MonoBehaviour
{
    [SerializeField] private int cantidadBalasSumar = 3;
    [SerializeField] private AudioClip clipAudioMunicion;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Disparar scriptDisparar = collision.GetComponent<Disparar>();

            if (scriptDisparar == null)
            {
                scriptDisparar = collision.GetComponentInParent<Disparar>();
            }

            if (scriptDisparar != null)
            {
                bool seRecogio = scriptDisparar.RecogerMunicion(cantidadBalasSumar);
                
                if (seRecogio)
                {
                    if (clipAudioMunicion != null)
                    {
                        AudioSource.PlayClipAtPoint(clipAudioMunicion, transform.position);
                    }

                    gameObject.SetActive(false);
                }
            }
        }
    }
}