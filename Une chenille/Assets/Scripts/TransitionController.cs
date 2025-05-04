using UnityEngine;
using UnityEngine.UI;

public class TransitionController : MonoBehaviour
{
    public Image fonduImage; // UI Image noire en plein écran
    public float vitesseFondu = 2f;

    private bool enCours = false;

    public void LancerTransition()
    {
        //if (!enCours) StartCoroutine(FonduVersNoir());
    }

 
}
