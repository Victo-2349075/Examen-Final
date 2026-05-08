using UnityEngine;

// Gère tous les sons du jeu : alarme, ambiance, extinction
public class GestionnaireAudio : MonoBehaviour
{
    [Header("Sources audio")]
    [SerializeField] private AudioSource sourceAlarme;
    [SerializeField] private AudioSource sourceAmbiance;

    [Header("Clips")]
    [SerializeField] private AudioClip clipAlarme;
    [SerializeField] private AudioClip clipAmbiance;
    [SerializeField] private AudioClip clipExtinction;

    public static GestionnaireAudio Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        // Ambiance démarre dès le début
        if (clipAmbiance != null)
        {
            sourceAmbiance.clip = clipAmbiance;
            sourceAmbiance.loop = true;
            sourceAmbiance.Play();
        }

        // Alarme démarre après le délai d'apparition des feux
        Invoke(nameof(DemarrerAlarme), 3f);
    }

    private void DemarrerAlarme()
    {
        if (clipAlarme != null)
        {
            sourceAlarme.clip = clipAlarme;
            sourceAlarme.loop = true;
            sourceAlarme.Play();
        }
    }

    public void ArreterAlarme()
    {
        sourceAlarme.Stop();
    }

    // Appelé par le script Feu quand un feu est éteint
    public void JouerSonExtinction()
    {
        sourceAmbiance.PlayOneShot(clipExtinction);
    }
}