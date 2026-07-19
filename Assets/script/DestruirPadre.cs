using UnityEngine;

public class DestruirPadre : MonoBehaviour
{
    public bool destruirAlSoltar = true;

    void Awake()
    {
        int cantidadHijos = transform.childCount;
        Transform[] hijos = new Transform[cantidadHijos];

        for (int i = 0; i < cantidadHijos; i++)
        {
            hijos[i] = transform.GetChild(i);
        }

        foreach (Transform hijo in hijos)
        {
            hijo.SetParent(null);
        }

        if (destruirAlSoltar)
        {
            Destroy(gameObject);
        }
    }
}