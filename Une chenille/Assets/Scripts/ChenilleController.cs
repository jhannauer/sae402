using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChenilleController : MonoBehaviour
{
    [Header("Déplacement")]
    public float vitesseVerticale = 0.1f;
    public float vitesseLatérale = 0.3f;

    [Header("Références")]
    public Transform tronc;
    public Transform positionBasDuTronc;
    public TransitionController transition;

    [Header("Animation")]
    public Animator animator;
    public float seuilMouvement = 0.01f;

    private float angleSurTronc = 0f;
    private bool peutBouger = true;
    private bool collisionDéjàDétectée = false;
    private Vector3 positionPrécédente;
    private bool enMouvement = false;

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
        }

        positionPrécédente = transform.position;
    }

    void Update()
    {
        if (!peutBouger)
        {
            if (animator != null && enMouvement)
            {
                animator.SetBool("EnDeplacement", false);
                enMouvement = false;
            }
            return;
        }

        positionPrécédente = transform.position;

        // Contrôles clavier
        float inputY = 0f;
        if (Input.GetKey(KeyCode.W)) inputY = 0.1f;
        else if (Input.GetKey(KeyCode.S)) inputY = -0.1f;

        float nouvelleY = transform.position.y + inputY * vitesseVerticale * Time.deltaTime;

        float inputX = 0f;
        if (Input.GetKey(KeyCode.A)) inputX = 0.1f;
        else if (Input.GetKey(KeyCode.D)) inputX = -0.1f;

        angleSurTronc += inputX * vitesseLatérale * Time.deltaTime;

        float rayon = 0.5f;
        float posX = tronc.position.x + Mathf.Cos(angleSurTronc) * rayon;
        float posZ = tronc.position.z + Mathf.Sin(angleSurTronc) * rayon;

        transform.position = new Vector3(posX, nouvelleY, posZ);

        // Orientation vers le centre du tronc
        Vector3 direction = tronc.position - transform.position;
        direction.y = 0f;
        transform.rotation = Quaternion.LookRotation(direction);

        GérerAnimation();
    }

    void GérerAnimation()
    {
        if (animator != null)
        {
            float distanceParcourue = Vector3.Distance(transform.position, positionPrécédente);
            bool estEnMouvement = distanceParcourue > seuilMouvement;

            if (estEnMouvement != enMouvement)
            {
                animator.SetBool("EnDeplacement", estEnMouvement);
                enMouvement = estEnMouvement;
            }

            if (estEnMouvement)
            {
                float vitesseDeplacement = distanceParcourue / Time.deltaTime;
                animator.SetFloat("VitesseDeplacement", Mathf.Clamp(vitesseDeplacement * 2f, 0.5f, 2f));
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collisionDéjàDétectée) return;

        if (other.CompareTag("LigneArrivee"))
        {
            collisionDéjàDétectée = true;
            peutBouger = false;

            if (animator != null)
            {
                animator.SetBool("EnDeplacement", false);
                enMouvement = false;
            }

            if (transition != null)
            {
                transition.LancerTransition();
            }

            StartCoroutine(PasserALaCinematiqueApresDelai(5f));
            return;
        }

        if (other.CompareTag("Cible"))
        {
            collisionDéjàDétectée = true;

            CibleController cible = other.GetComponent<CibleController>();
            if (cible != null) cible.StopperMouvement();

            StartCoroutine(BloquerEtRéinitialiser());
        }
    }

    IEnumerator PasserALaCinematiqueApresDelai(float delai)
    {
        yield return new WaitForSeconds(delai);
        SceneManager.LoadScene("cinematique_2_cocon"); 
    }

    IEnumerator BloquerEtRéinitialiser()
    {
        peutBouger = false;

        if (animator != null)
        {
            animator.SetBool("EnDeplacement", false);
            enMouvement = false;
        }

        yield return new WaitForSeconds(2f);

        if (positionBasDuTronc != null)
        {
            float durée = 1.5f;
            float temps = 0f;
            Vector3 depart = transform.position;
            Vector3 cible = positionBasDuTronc.position;

            while (temps < durée)
            {
                transform.position = Vector3.Lerp(depart, cible, temps / durée);
                temps += Time.deltaTime;
                yield return null;
            }

            transform.position = cible;
        }

        peutBouger = true;
        collisionDéjàDétectée = false;
    }
}
