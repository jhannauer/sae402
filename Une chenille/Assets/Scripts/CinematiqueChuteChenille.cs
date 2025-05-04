using UnityEngine;

public class CinematiqueChuteChenille : MonoBehaviour
{
    public Transform[] waypoints;
    public float vitessePosition = 2f;
    public float vitesseRotation = 5f;
    public float boostFinal = 3f; // Multiplicateur de vitesse pour les deux derniers waypoints
    private int indexActuel = 0;

    void Update()
    {
        if (indexActuel >= waypoints.Length) return;

        Transform cible = waypoints[indexActuel];

        // Si on est dans les 2 derniers waypoints, appliquer le boost
        int dernierIndex = waypoints.Length - 1;
        float vitesseActuelle = (indexActuel >= dernierIndex - 1)
            ? vitessePosition * boostFinal
            : vitessePosition;

        // Déplacement vers la position du waypoint
        transform.position = Vector3.MoveTowards(
            transform.position,
            cible.position,
            vitesseActuelle * Time.deltaTime
        );

        // Rotation vers l'orientation du waypoint
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            cible.rotation,
            vitesseRotation * Time.deltaTime
        );

        // Si proche du waypoint, passer au suivant
        if (Vector3.Distance(transform.position, cible.position) < 0.05f)
        {
            indexActuel++;
        }
    }
}
