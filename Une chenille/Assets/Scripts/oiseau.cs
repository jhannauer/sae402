using UnityEngine;
using System.Collections;

public class RandomMover : MonoBehaviour
{
    public Vector3 tailleZone = new Vector3(10f, 0f, 10f); // Taille de la zone de déplacement
    public float moveSpeed = 50; // Vitesse de déplacement
    public float waitTime = 0;  // Temps d'attente entre les déplacements
    public float rotationSpeed = 30; // Vitesse de rotation

    private Vector3 startPosition;
    private Vector3 targetPosition;

    void Start()
    {
        startPosition = transform.position;
        StartCoroutine(MoveRandomly());
    }

    IEnumerator MoveRandomly()
    {
        while (true)
        {
            // Choisir une position aléatoire dans la zone
            targetPosition = startPosition + new Vector3(
            Random.Range(-tailleZone.x / 2f, tailleZone.x / 2f),
            0f,
            Random.Range(-tailleZone.z / 2f, tailleZone.z / 2f)
            );

            // Déplacement vers la position cible
            while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                // Calculer la direction
                Vector3 direction = (targetPosition - transform.position).normalized;

                // Tourner vers la direction
                if (direction != Vector3.zero) {
                    Quaternion lookRotation = Quaternion.LookRotation(direction);
                    lookRotation *= Quaternion.Euler(0f, 180f, 0f); // Correction de 180° sur l'axe Y
                    transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
                }

                // Déplacer vers la cible
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }

            // Attendre un certain temps avant de choisir une nouvelle position
            yield return new WaitForSeconds(waitTime);
        }
    }

    // Visualisation de la zone dans l'éditeur
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, tailleZone);
    }
}
