using UnityEngine;
using UnityEngine.UI;

// Gère les interactions du menu principal
public class MenuPrincipal : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private Button boutonCommencer;

    void Start()
    {
        // Abonne le bouton à la méthode DemarrerPartie
        boutonCommencer.onClick.AddListener(OnClicCommencer);
    }

    private void OnClicCommencer()
    {
        GestionnaireJeu.Instance.DemarrerPartie();
    }

    void OnDestroy()
    {
        boutonCommencer.onClick.RemoveAllListeners();
    }
}