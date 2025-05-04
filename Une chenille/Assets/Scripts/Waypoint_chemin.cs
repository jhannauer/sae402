using UnityEngine;

public class Waypoint_chemin : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 3f;
    public float reachDistance = 0.5f;
    public bool loop = true;

    private int currentWaypointIndex = 0;

    void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[currentWaypointIndex];
        Vector3 direction = (target.position - transform.position);
        direction.y = 0f; // optionnel : ignorer la hauteur si sur terrain plat

        // Si on est proche du point, on passe au suivant
        if (direction.magnitude < reachDistance)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                if (loop)
                    currentWaypointIndex = 0;
                else
                    enabled = false;
            }
            return;
        }

        // Déplacement
        Vector3 moveDir = direction.normalized;
        transform.position += moveDir * speed * Time.deltaTime;

        // Orientation (si ton modèle regarde -Z, utilise LookRotation avec Vector3.back)
        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }
}
