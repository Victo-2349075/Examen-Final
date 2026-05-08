using UnityEngine;
using UnityEngine.UI;

// Gère les interactions du menu principal
public class MenuPrincipal : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private Button boutonCommencer;

    void Start()
    {
        if (GestionnaireJeu.Instance == null)
        {
            GameObject go = new GameObject("GestionnaireJeu");
            go.AddComponent<GestionnaireJeu>();
        }

        if (boutonCommencer == null)
        {
            Debug.LogError("MenuPrincipal: boutonCommencer n'est pas assigné.");
            return;
        }

        // Abonne le bouton à la méthode DemarrerPartie
        boutonCommencer.onClick.AddListener(OnClicCommencer);
    }

    private void OnClicCommencer()
    {
        GestionnaireJeu.Instance.DemarrerPartie();
    }

    void OnDestroy()
    {
        if (boutonCommencer != null)
            boutonCommencer.onClick.RemoveListener(OnClicCommencer);
    }
}
