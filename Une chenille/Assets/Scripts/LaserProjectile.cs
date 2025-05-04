using UnityEngine;

public class LaserProjectile : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime); // Pour éviter que le laser reste éternellement
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Oiseau"))
        {
            Destroy(other.gameObject); // Détruit l'oiseau
        }

        // Détruit le laser à l'impact avec n'importe quoi
        Destroy(gameObject);
    }
}
