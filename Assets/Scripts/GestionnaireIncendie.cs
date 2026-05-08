using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Gère l'apparition et le suivi des feux dans les pièces
public class GestionnaireIncendie : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject prefabFeu;

    [Header("Points d'apparition des feux (un par pièce)")]
    [SerializeField] private Transform[] pointsFeu;

    [Header("Délai avant apparition (secondes)")]
    [SerializeField] private float delaiApparition = 3f;

    private List<GameObject> feuxActifs = new List<GameObject>();

    void Start()
    {
        StartCoroutine(InitialiserFeux());
    }

    private IEnumerator InitialiserFeux()
    {
        yield return new WaitForSeconds(delaiApparition);

        if (prefabFeu == null || pointsFeu == null || pointsFeu.Length == 0)
        {
            Debug.LogError("GestionnaireIncendie: prefabFeu ou pointsFeu manquants.");
            yield break;
        }

        // Enregistre le nombre total de feux dans le gestionnaire
        if (GestionnaireJeu.Instance != null)
            GestionnaireJeu.Instance.feuxTotal = pointsFeu.Length;

        foreach (Transform point in pointsFeu)
        {
            GameObject feu = Instantiate(prefabFeu, point.position, point.rotation);
            feuxActifs.Add(feu);
        }
    }

    // Appelé par le script Feu quand un feu est éteint
    public void NotifierFeuEteint(GameObject feu)
    {
        feuxActifs.Remove(feu);
        if (GestionnaireJeu.Instance != null)
            GestionnaireJeu.Instance.FeuEteint();
    }
}
