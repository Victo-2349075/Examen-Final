using UnityEngine;
using System.Collections;

// Comportement d'un feu : détecte l'extincteur et gère son extinction
public class Feu : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GameObject effetFeu;
    [SerializeField] private Light lumiereFeu;

    [Header("Paramètres")]
    [SerializeField] private float dureeExtinction = 2f;

    private bool enCoursExtinction = false;
    private GestionnaireIncendie gestionnaireIncendie;

    void Start()
    {
        gestionnaireIncendie = FindObjectOfType<GestionnaireIncendie>();
    }

    public void DemarrerExtinction()
    {
        if (enCoursExtinction) return;
        enCoursExtinction = true;
        StartCoroutine(Eteindre());
    }

    private IEnumerator Eteindre()
    {
        if (lumiereFeu == null)
            yield break;

        float tempsDepart = Time.time;
        float intensiteDepart = lumiereFeu.intensity;

        while (Time.time - tempsDepart < dureeExtinction)
        {
            float progression = (Time.time - tempsDepart) / dureeExtinction;
            lumiereFeu.intensity = Mathf.Lerp(intensiteDepart, 0f, progression);
            yield return null;
        }

        // Joue le son d'extinction
        if (GestionnaireAudio.Instance != null)
            GestionnaireAudio.Instance.JouerSonExtinction();

        if (effetFeu != null)
            effetFeu.SetActive(false);
        lumiereFeu.gameObject.SetActive(false);
        if (gestionnaireIncendie != null)
            gestionnaireIncendie.NotifierFeuEteint(gameObject);

        Destroy(gameObject, 0.5f);
    }
}
