using UnityEngine;

public class PapillonCollecte : MonoBehaviour
{

public GestionQuetes gestionQuetes;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fleur"))
        {
            // Appelle le système de quête pour ajouter 1 pollen
            gestionQuetes.AjouterProgression(1);


            // Détruit ou désactive la fleur
            Destroy(other.gameObject); // ou other.gameObject.SetActive(false);
        }
    }
}