using UnityEngine;
using UnityEngine.SceneManagement;

// Singleton persistant qui gère l'état global du jeu
public class GestionnaireJeu : MonoBehaviour
{
    public static GestionnaireJeu Instance { get; private set; }

    [Header("État du jeu")]
    public int feuxEteints = 0;
    public int feuxTotal = 0;
    public float tempsEcoule = 0f;
    public bool partieEnCours = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitialiserSingleton()
    {
        if (Instance != null) return;

        GameObject go = new GameObject("GestionnaireJeu");
        go.AddComponent<GestionnaireJeu>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (partieEnCours)
            tempsEcoule += Time.deltaTime;
    }

    public void DemarrerPartie()
    {
        feuxEteints = 0;
        feuxTotal = 0;
        tempsEcoule = 0f;
        partieEnCours = true;
        SceneManager.LoadScene("Jeu");
    }

    public void FeuEteint()
    {
        feuxEteints++;
        if (feuxEteints >= feuxTotal)
            TerminerPartie();
    }

    public void TerminerPartie()
    {
        partieEnCours = false;

        // Arrête l'alarme avant de changer de scène
        if (GestionnaireAudio.Instance != null)
            GestionnaireAudio.Instance.ArreterAlarme();

        SceneManager.LoadScene("GameOver");
    }

    public void Recommencer()
    {
        DemarrerPartie();
    }
}
