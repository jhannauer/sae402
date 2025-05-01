using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GestionQuetes : MonoBehaviour
{
    public TextMeshProUGUI texteQuete;
    public Slider barreQuete;

    private List<Quete> quetes = new List<Quete>();
    private int indexQueteActive = 0;

    void Start()
    {
        // Exemple de quêtes
        quetes.Add(new Quete("Fuir l'oiseau en vous cachant dans l'arbre'", 1));      // quete 1 : dès qu'on fuit = +1
        quetes.Add(new Quete("Chercher du pollen", 10)); // quete 2 : ramasser 10 pollen
        quetes.Add(new Quete("Trouver une un fruit", 1));
        quetes.Add(new Quete("Manger le fruit", 1));
        quetes.Add(new Quete("Tuer tout les oiseaux", 5));
        quetes.Add(new Quete("Vous n'avez plus rien à faire dans ce monde, monter dans l'espace", 1));

        AfficherQuete();
    }

     void AfficherQuete()
    {
        if (indexQueteActive >= quetes.Count) return;

        Quete q = quetes[indexQueteActive];
        texteQuete.text = $"Quête {indexQueteActive + 1} : {q.titre} ({q.progression}/{q.objectif})";
        barreQuete.maxValue = q.objectif;
        barreQuete.value = q.progression;
    }

    public void AjouterProgression(int valeur)
    {
        if (indexQueteActive >= quetes.Count) return;

        Quete q = quetes[indexQueteActive];
        q.AjouterProgression(valeur);
        barreQuete.value = q.progression;
        texteQuete.text = $"{q.titre} ({q.progression}/{q.objectif})";


        if (q.estTerminee)
        {
            indexQueteActive++;
            if (indexQueteActive < quetes.Count)
            {
                AfficherQuete();
            }
            else
            {
                texteQuete.text = "Toutes les quêtes sont terminées !";
                barreQuete.gameObject.SetActive(false);
            }
        }
    }
}