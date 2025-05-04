using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class Load3 : MonoBehaviour
{
    public GameObject gameOverCanvas; 
    
    public void reload()
    {
        Time.timeScale = 1; 
        gameOverCanvas.SetActive(false); 
        SceneManager.LoadScene(3); 
    }
}