using UnityEngine;
using System.Collections;

public class CibleController : MonoBehaviour
{
    [Header("Références")]
    public Transform tronc;

    [Header("Configuration du mouvement")]
    [Range(0.0001f, 0.1f)] public float rayon = 0.01f;
    [Range(1f, 5f)] public float vitesse;
    public float decalageHauteur = 1.5f;

    [Header("Position relative (optionnel)")]
    public bool utiliserPositionRelative = false;
    public Vector3 positionRelative = Vector3.zero;

    private float angle;
    private bool estActive = true;
    private Renderer rendu;
    private Color couleurInitiale;

    void Start()
    {
        vitesse = Random.Range(1f, 2.5f);
        angle = Random.Range(0f, 360f);

        rendu = GetComponentInChildren<Renderer>() ?? GetComponent<Renderer>();
        if (rendu != null)
        {
            couleurInitiale = rendu.material.color;
        }

        if (tronc == null)
        {
            Debug.LogError("CibleController : Tronc non défini !");
        }
    }

    void Update()
    {
        if (!estActive || tronc == null) return;

        if (utiliserPositionRelative)
        {
            transform.position = tronc.position + positionRelative;
        }
        else
        {
            angle += vitesse * Time.deltaTime;
            float posX = tronc.position.x + Mathf.Cos(angle) * rayon;
            float posZ = tronc.position.z + Mathf.Sin(angle) * rayon;
            float posY = tronc.position.y + decalageHauteur;

            transform.position = new Vector3(posX, posY, posZ);
        }

        Vector3 direction = tronc.position - transform.position;
        if (direction.magnitude > 0.0001f)
        {
            direction.y = 0f;
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void StopperMouvement()
    {
        estActive = false;
        if (rendu != null)
        {
            rendu.material.color = Color.red;
        }

        StartCoroutine(ReprendreMouvementAprèsDelai());
    }

    private IEnumerator ReprendreMouvementAprèsDelai()
    {
        yield return new WaitForSeconds(5f);
        estActive = true;

        if (rendu != null)
        {
            rendu.material.color = couleurInitiale;
        }
    }

    public void DefinirRayon(float nouveauRayon)
    {
        rayon = Mathf.Max(0.0001f, nouveauRayon);
    }

    public void PlacerSurTronc()
    {
        utiliserPositionRelative = true;
        positionRelative = Vector3.zero;

        if (tronc != null)
        {
            transform.position = tronc.position;
        }
    }
}
