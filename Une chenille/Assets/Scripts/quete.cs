using UnityEngine;

public class Quete
{
    public string titre;
    public bool estTerminee;
    public int objectif;         // ex : 10 pollen
    public int progression;      // ex : 3/10 pollen

    public Quete(string titre, int objectif)
    {
        this.titre = titre;
        this.objectif = objectif;
        this.progression = 0;
        this.estTerminee = false;
    }

    public void AjouterProgression(int valeur)
    {
        if (estTerminee) return;
        progression += valeur;
        if (progression >= objectif)
        {
            progression = objectif;
            estTerminee = true;
        }
    }

    public float Pourcentage()
    {
        return objectif > 0 ? (float)progression / objectif : 1f;
    }
}
