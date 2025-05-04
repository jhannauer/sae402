using UnityEngine;
using System.Collections;

public class chenille_despawn : MonoBehaviour
{
    public string tagCible = "Cocon";
    public float dureeDisparition = 2f;   
    public Vector3 tailleFinale = Vector3.zero;

    private bool estEnTrainDeDisparaitre = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!estEnTrainDeDisparaitre && other.CompareTag(tagCible))
        {
            StartCoroutine(Rapetisser());
        }
    }

    IEnumerator Rapetisser()
    {
        estEnTrainDeDisparaitre = true;

        Vector3 tailleInitiale = transform.localScale;
        float temps = 0f;

        while (temps < dureeDisparition)
        {
            transform.localScale = Vector3.Lerp(tailleInitiale, tailleFinale, temps / dureeDisparition);
            temps += Time.deltaTime;
            yield return null;
        }

        transform.localScale = tailleFinale;

        gameObject.SetActive(false);
    }
}
