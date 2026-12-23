using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class RoundManager : MonoBehaviour
{
    [SerializeField] private BuildingUI ui;
    [SerializeField] private List<SegmentStorage> storages = new List<SegmentStorage>();
    [SerializeField] private DemendManger demendManger;
    [SerializeField] private AnimateCharacter animateCharacter;
    [SerializeField] private RectTransform general;
    [SerializeField] private RectTransform speechBubble;
    [SerializeField] private TMP_Text speechBubbleText;
    [SerializeField] private Button weiterButton;
    public int currentRound {  get; private set; }

    [SerializeField] private List<TransportManager> transports = new List<TransportManager>();
    private bool isRoundLocked;

    public event Action<int> OnRoundEnded;

    private void OnEnable() //Event von der Ui abonnieren
    {
        ui.OnNextRoundPressed += StartNextRound;
    }

    public void StartNextRound(bool isRoundFinished)
    {
        if (isRoundFinished == false || isRoundLocked == true)
        {
           return;
        }

        isRoundLocked = true;
        ui.SetRoundButtonActive(false);

        foreach (SegmentStorage storage in storages)
        {
            storage.ProducePerRound();
        }

        foreach (TransportManager transport in transports)
        {
            transport.StartTransport();
        }

        currentRound++;
        demendManger.CheckDemandsForRound(currentRound);

        StartCoroutine(WaitForCarts());

        if (currentRound == 10)
        {
            animateCharacter.StartFadeIn(general, "right");
            speechBubble.gameObject.SetActive(true);
            // Erst hier anmelden: Das Tutorial nutzt denselben Weiter-Knopf fuer die Dialoge des Generals.
            weiterButton.onClick.AddListener(EndAktOne);
            speechBubbleText.text = "Wir müssen weiterziehen. Ihr habt gut geliefert. Dieses Mal bleibt Ihr verschont.";
        }
    }

    private IEnumerator WaitForCarts()
    {
        while (transports.Exists(transport => transport.HasActiveTrip()))
        {
            yield return null;
        }

        isRoundLocked = false;
        ui.SetRoundButtonActive(true);

        OnRoundEnded?.Invoke(currentRound);
    }

    private void EndAktOne()
    {
        SceneManager.LoadScene("StartScreen");
    }

    private void OnDisable() //Event wieder deabonnieren
    {
        ui.OnNextRoundPressed -= StartNextRound;
    }

  
}
