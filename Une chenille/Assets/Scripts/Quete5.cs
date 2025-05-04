using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Quete5 : MonoBehaviour
{
    public TextMeshProUGUI texteQuete;
    public string sceneToLoad; // Name of the scene to load after completing the quest

    private List<Quete> quetes = new List<Quete>();
    private int indexQueteActive = 0;

    void Start()
    {
        quetes.Add(new Quete("Tuer les oiseau", 5)); // Set the objective to 5

        AfficherQuete();
    }

    void Update()
    {
        // Check if the active quest is completed
        if (indexQueteActive < quetes.Count && quetes[indexQueteActive].progression >= quetes[indexQueteActive].objectif)
        {
            ChargerScene();
        }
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

    public void IncrementerProgression()
    {
        if (indexQueteActive < quetes.Count)
        {
            quetes[indexQueteActive].progression++;
            AfficherQuete();
        }
    }

    void ChargerScene()
    {
        SceneManager.LoadScene(0);
    }

    public void OiseauDetruit()
    {
        IncrementerProgression();
    }
}

public class Quetes
{
    public string titre;
    public int objectif;
    public int progression;

    public Quetes(string titre, int objectif)
    {
        this.titre = titre;
        this.objectif = objectif;
        this.progression = 0;
    }
}