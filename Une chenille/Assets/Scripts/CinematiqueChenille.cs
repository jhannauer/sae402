using UnityEngine;

public class CinematiqueChenille : MonoBehaviour
{
    public Transform[] waypoints;
    public float vitesse = 2f;
    public float vitesseRotation = 5f;
    private int indexActuel = 0;

    void Update()
    {
        if (indexActuel >= waypoints.Length) return;

        Transform cible = waypoints[indexActuel];

        // Mouvement vers le waypoint
        transform.position = Vector3.MoveTowards(transform.position, cible.position, vitesse * Time.deltaTime);

        // Rotation vers la rotation du waypoint
        transform.rotation = Quaternion.Slerp(transform.rotation, cible.rotation, vitesseRotation * Time.deltaTime);

        // Passage au waypoint suivant
        if (Vector3.Distance(transform.position, cible.position) < 0.05f &&
            Quaternion.Angle(transform.rotation, cible.rotation) < 1f)
        {
            indexActuel++;
        }
    }
}
