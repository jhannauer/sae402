using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class gestionquete_3 : MonoBehaviour
{
    public TextMeshProUGUI texteQuete;

    private List<Quete> quetes = new List<Quete>();
    private int indexQueteActive = 0;

    void Start()
    {
        quetes.Add(new Quete("Fuyez l'oiseau !", 1));

        AfficherQuete();
    }

     void AfficherQuete()
    {
        if (indexQueteActive >= quetes.Count) return;

        Quete q = quetes[indexQueteActive];
        string texte = q.titre;
        bool afficherProgression = q.objectif > 0;

        if (afficherProgression)
        {
            texte += $" ({q.progression}/{q.objectif})";
        }

        texteQuete.text = texte;
    }
    
}
