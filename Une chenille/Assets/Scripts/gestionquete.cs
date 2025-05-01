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
        //quetes.Add(new Quete("Fuir l'oiseau en vous cachant dans l'arbre", 0));      // quete 1 : dès qu'on fuit = +1
        quetes.Add(new Quete("Chercher du pollen", 10)); // quete 2 : ramasser 10 pollen
        quetes.Add(new Quete("Trouver un fruit", 1));
        quetes.Add(new Quete("Manger le fruit", 1));
        quetes.Add(new Quete("Tuer tout les oiseaux", 5));
        quetes.Add(new Quete("Vous n'avez plus rien à faire dans ce monde, monter dans l'espace", 0));

        AfficherQuete();
    }

     void AfficherQuete()
    {
        if (indexQueteActive >= quetes.Count) return;

        Quete q = quetes[indexQueteActive];
        string texte = $"Quête {indexQueteActive + 1} : {q.titre}";
        bool afficherProgression = q.objectif > 0;

        if (afficherProgression)
        {
            texte += $" ({q.progression}/{q.objectif})";
            barreQuete.gameObject.SetActive(true);
            barreQuete.maxValue = q.objectif;
            barreQuete.value = q.progression;
        }
        else
        {
            barreQuete.gameObject.SetActive(false);
        }

        texteQuete.text = texte;
        barreQuete.maxValue = q.objectif;
        barreQuete.value = q.progression;
    }

    public void AjouterProgression(int valeur)
    {
        if (indexQueteActive >= quetes.Count) return;

        Quete q = quetes[indexQueteActive];
        q.AjouterProgression(valeur);
        barreQuete.value = q.progression;
        texteQuete.text = $"Quête {indexQueteActive + 1} : {q.titre}" +
         (q.objectif > 0 ? $" ({q.progression}/{q.objectif})" : "");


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