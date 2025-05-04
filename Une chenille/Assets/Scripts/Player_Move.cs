using UnityEngine;
using UnityEngine.SceneManagement;
public class Player_Move : MonoBehaviour
{
    public CharacterController controller;
    public Transform cam;

    public float speed = 6f;
    public float verticalSpeed = 3f; // Vitesse de montée/descente

    public float turnSmoothTime = 0.1f;
    float turnSmoothVelocity;

    private bool hasEatenFruit = false; // Variable pour vérifier si le fruit a été mangé


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fruit") && !hasEatenFruit)
        {
            hasEatenFruit = true; // Marque le fruit comme mangé
            Destroy(other.gameObject); // Supprime le fruit après récupération
            SceneManager.LoadScene(5); // Charge la Scène du jeu ayant la position 5
        }
    }

    void Update()
    {
        Cursor.lockState = CursorLockMode.Locked;

        // Récupération des entrées pour les mouvements horizontaux et verticaux
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        float elevation = (Input.GetKey(KeyCode.Space) ? 1 : 0) - (Input.GetKey(KeyCode.LeftShift) ? 1 : 0);

        // Calcul de la direction
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f || elevation != 0)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            moveDir.y = elevation * verticalSpeed;

            controller.Move(moveDir.normalized * speed * Time.deltaTime);
            Animator.SetBool("Volage", true);
        }
        else{
            Animator.SetBool("Volage", false);
        }
    }
}