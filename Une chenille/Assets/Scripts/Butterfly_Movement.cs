using UnityEngine;

public class Butterfly_Movement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float verticalSpeed = 3f;

    void Update()
    {
        Vector3 direction = Vector3.zero;

        // Déplacements horizontaux (ZQSD)
        if (Input.GetKey(KeyCode.Z))
            direction += transform.forward;
        if (Input.GetKey(KeyCode.S))
            direction -= transform.forward;
        if (Input.GetKey(KeyCode.Q))
            direction += transform.right;
        if (Input.GetKey(KeyCode.D))
            direction -= transform.right;

        // Monter (espace)
        if (Input.GetKey(KeyCode.Space))
            direction += Vector3.up;

        // Descendre (LShift)
        if (Input.GetKey(KeyCode.LeftShift))
            direction -= Vector3.up;

        // Déplacement
        transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }
}