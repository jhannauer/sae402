using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1); // Charge la Scène du jeu ayant la position 1
    }

    public void QuitGame() // Quitte le jeu
    {
        Application.Quit();
    }
}