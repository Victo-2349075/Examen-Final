using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;
using System.Collections.Generic;

// Gère la saisie et l'utilisation de l'extincteur sur les feux
public class Extincteur : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GameObject zoneExtinction;
    [SerializeField] private ParticleSystem jetExtincteur;

    [Header("Paramètres")]
    [SerializeField] private bool estSaisi = false;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable interactable;
    private readonly List<InputDevice> devicesMain = new List<InputDevice>();
    private readonly List<InputDevice> devicesSecondaire = new List<InputDevice>();

    void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (interactable == null)
        {
            Debug.LogError("Extincteur: XRGrabInteractable manquant.");
            enabled = false;
            return;
        }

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
        bool gachettePressee = TriggerPressee();

        if (gachettePressee)
            ActiverJet();
        else
            DesactiverJet();
    }

    private bool TriggerPressee()
    {
        devicesMain.Clear();
        devicesSecondaire.Clear();

        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeldInHand | InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Left, devicesMain);
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeldInHand | InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right, devicesSecondaire);

        return LireTrigger(devicesMain) || LireTrigger(devicesSecondaire);
    }

    private bool LireTrigger(List<InputDevice> devices)
    {
        foreach (InputDevice device in devices)
        {
            if (device.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed) && pressed)
                return true;
        }

        return false;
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
    private void OnTriggerStay(Collider autre)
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
