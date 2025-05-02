using UnityEngine;

public class PapillonCollecte : MonoBehaviour
{
    public GestionQuetes gestionQuetes;

    private bool aPrisFleur = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("coll" + other.gameObject.name);
        if (other.CompareTag("Fleur") && !aPrisFleur)
        {
            gestionQuetes.AjouterProgression(1); 
            Destroy(other.gameObject);
            aPrisFleur = true; 
        }
        else if (other.CompareTag("Arbre") && aPrisFleur)
        {
            Debug.Log("Papillon touche l’arbre avec une fleur.");
            gestionQuetes.AjouterProgression(1); 
            aPrisFleur = false; 
        }
    }
}
