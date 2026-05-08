using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Affiche le résultat et permet de recommencer
public class GameOver : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private TextMeshProUGUI texteTemps;
    [SerializeField] private Button boutonRecommencer;

    void Start()
    {
        if (boutonRecommencer == null || texteTemps == null)
        {
            Debug.LogError("GameOver: Références UI manquantes.");
            return;
        }

        AfficherTemps();
        boutonRecommencer.onClick.AddListener(OnClicRecommencer);
    }

    private void AfficherTemps()
    {
        if (GestionnaireJeu.Instance == null) return;

        float temps = GestionnaireJeu.Instance.tempsEcoule;
        int minutes = Mathf.FloorToInt(temps / 60f);
        int secondes = Mathf.FloorToInt(temps % 60f);

        // Formate le temps en MM:SS
        texteTemps.text = $"Temps : {minutes:00}:{secondes:00}";
    }

    private void OnClicRecommencer()
    {
        if (GestionnaireJeu.Instance != null)
            GestionnaireJeu.Instance.Recommencer();
    }

    void OnDestroy()
    {
        boutonRecommencer.onClick.RemoveListener(OnClicRecommencer);
    }
}
