using UnityEngine;

public class LigneArrivee : MonoBehaviour
{
    private Renderer rendu;

    void Start()
    {
        rendu = GetComponent<Renderer>() ?? GetComponentInChildren<Renderer>();
        if (rendu != null)
        {
            rendu.material.color = Color.white; // Couleur initiale
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Chenille")) // Assure-toi que ta chenille a ce tag
        {
            if (rendu != null)
            {
                rendu.material.color = Color.green;
            }
        }
    }
}
