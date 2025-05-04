using UnityEngine;
using UnityEngine.SceneManagement; // Make sure to include this namespace for scene management

public class OnTriggerScene3 : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Load the next scene (Scene3) when the player enters the trigger
            SceneManager.LoadScene(4);
        }
    }
}
