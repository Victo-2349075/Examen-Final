using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// Gère la saisie et l'utilisation de l'extincteur sur les feux
public class Extincteur : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GameObject zoneExtinction;
    [SerializeField] private ParticleSystem jetExtincteur;

    [Header("Paramètres")]
    [SerializeField] private bool estSaisi = false;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        // Abonne les événements de saisie et relâchement
        interactable.selectEntered.AddListener(OnSaisi);
        interactable.selectExited.AddListener(OnRelache);

        // La zone d'extinction est inactive jusqu'à ce qu'on appuie sur la gâchette
        zoneExtinction.SetActive(false);
    }

    private void OnSaisi(SelectEnterEventArgs args)
    {
        estSaisi = true;
    }

    private void OnRelache(SelectExitEventArgs args)
    {
        estSaisi = false;
        DesactiverJet();
    }

    void Update()
    {
        if (!estSaisi) return;

        // Gâchette droite ou gauche pour activer le jet
        bool gachettePressee = false;

        var controllers = FindObjectsOfType<ActionBasedController>();
        foreach (var ctrl in controllers)
        {
            if (ctrl.activateAction.action.ReadValue<float>() > 0.1f)
            {
                gachettePressee = true;
                break;
            }
        }

        if (gachettePressee)
            ActiverJet();
        else
            DesactiverJet();
    }

    private void ActiverJet()
    {
        zoneExtinction.SetActive(true);
        if (jetExtincteur != null && !jetExtincteur.isPlaying)
            jetExtincteur.Play();
    }

    private void DesactiverJet()
    {
        zoneExtinction.SetActive(false);
        if (jetExtincteur != null && jetExtincteur.isPlaying)
            jetExtincteur.Stop();
    }

    // Détecte le contact avec un feu via la ZoneExtinction
    private void OnTriggerEnter(Collider autre)
    {
        if (!zoneExtinction.activeSelf) return;

        Feu feu = autre.GetComponentInParent<Feu>();
        if (feu != null)
            feu.DemarrerExtinction();
    }

    void OnDestroy()
    {
        interactable.selectEntered.RemoveListener(OnSaisi);
        interactable.selectExited.RemoveListener(OnRelache);
    }
}