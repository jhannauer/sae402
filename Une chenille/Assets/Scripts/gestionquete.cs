using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GestionQuetes : MonoBehaviour
{
    public TextMeshProUGUI texteQuete;
    public Slider barreQuete;

    private List<Quete> quetes = new List<Quete>();
    private int indexQueteActive = 0;

    void Start()
    {
        quetes.Add(new Quete("Chercher du pollen", 1));
        quetes.Add(new Quete("Retourner dans l'arbre", 0));
        quetes.Add(new Quete("Chercher du pollen", 1));
        quetes.Add(new Quete("Retourner dans l'arbre", 0));
        quetes.Add(new Quete("Chercher du pollen", 1));
        quetes.Add(new Quete("Retourner dans l'arbre", 0));
        quetes.Add(new Quete("Chercher du pollen", 1));
        quetes.Add(new Quete("Retourner dans l'arbre", 0));
        quetes.Add(new Quete("Chercher du pollen dernière fois", 1));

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
        Debug.Log("prog " + indexQueteActive + " val " + valeur);

        if (indexQueteActive >= quetes.Count) return;

        Quete q = quetes[indexQueteActive];
        q.AjouterProgression(valeur);
        barreQuete.value = q.progression;
        texteQuete.text = q.titre + (q.objectif > 0 ? $" ({q.progression}/{q.objectif})" : "");


        if (q.estTerminee)
        {
            indexQueteActive++;
            if (indexQueteActive < quetes.Count)
            {
                AfficherQuete();
            }

            else if(q.titre=="Chercher du pollen dernière fois")
            {
                SceneManager.LoadScene(3);
                barreQuete.gameObject.SetActive(false);
            }
        }
    }
    

}