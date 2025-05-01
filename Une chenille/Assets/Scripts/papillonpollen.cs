using UnityEngine;

public class PapillonCollecte : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fleur"))
        {
            // Appelle le système de quête pour ajouter 1 pollen
            GameObject.Find("QueteManager").GetComponent<GestionQuetes>().AjouterProgression(1);

            // Détruit ou désactive la fleur
            Destroy(other.gameObject); // ou other.gameObject.SetActive(false);
        }
    }
}