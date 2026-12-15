using System;
using DiscordRPC;
using Lachee.Discord;
using UnityEngine;
using UnityEngine.SceneManagement;
public class DiscordPresenceManager : MonoBehaviour
{
    private const string ResourcesName = "DiscordPresence";
    private enum PresenceContext { Menu, Tutorial, Run, RunWon, RunLost }

    [Header("References")]
    [SerializeField] private DiscordManager discordManager;
    [SerializeField] private RunDataSO runData;

    [Header("Scenes")]
    [SerializeField] private string gameScene = "MainScene";
    [SerializeField] private string tutorialScene = "Tutorial";

    [Header("Discord assets")]
    [SerializeField] private string largeImageKey = "balatruco_logo";
    [SerializeField] private string largeImageText = "Balatruco";

    [Header("Config")]
    [SerializeField] private float minSecondsBetweenUpdates = 2f;

    private static DiscordPresenceManager activeInstance;
    private PresenceContext context = PresenceContext.Menu;
    private DateTime runStart = DateTime.UtcNow;
    private int chico, mesa, handsLeft, pointsNeeded, money;
    private float mesaScore;
    private float nextUpdateTime;
    private bool paused;
    private bool hasPendingChanges = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateOnStartup()
    {
        if (activeInstance != null)
            return;

        DiscordPresenceManager prefab = Resources.Load<DiscordPresenceManager>(ResourcesName);

        if (prefab != null)
            Instantiate(prefab);
    }
    private void Awake()
    {
        if (activeInstance != null && activeInstance != this)
        {
            Destroy(gameObject);
            return;
        }
        activeInstance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameplayEvents.OnRunInfoChanged += OnRunInfoChanged;
        GameplayEvents.OnMesaStarted += OnMesaStarted;
        GameplayEvents.OnScoreCalculated += OnScoreCalculated;
        GameplayEvents.OnMoneyChanged += OnMoneyChanged;
        GameplayEvents.OnPauseChanged += OnPauseChanged;
        GameplayEvents.OnRunWon += OnRunWon;
        GameplayEvents.OnRunLost += OnRunLost;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameplayEvents.OnRunInfoChanged -= OnRunInfoChanged;
        GameplayEvents.OnMesaStarted -= OnMesaStarted;
        GameplayEvents.OnScoreCalculated -= OnScoreCalculated;
        GameplayEvents.OnMoneyChanged -= OnMoneyChanged;
        GameplayEvents.OnPauseChanged -= OnPauseChanged;
        GameplayEvents.OnRunWon -= OnRunWon;
        GameplayEvents.OnRunLost -= OnRunLost;
    }
    private void OnDestroy()
    {
        if (activeInstance == this)
            activeInstance = null;
    }
    private void Update()
    {
        if (!hasPendingChanges || Time.unscaledTime < nextUpdateTime || !TrySendPresence())
            return;

        hasPendingChanges = false;
        nextUpdateTime = Time.unscaledTime + minSecondsBetweenUpdates;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        paused = false;

        if (scene.name == gameScene)
        {
            runStart = DateTime.UtcNow;
            chico = mesa = handsLeft = pointsNeeded = money = 0;
            mesaScore = 0;
            SetContext(PresenceContext.Run);
        }
        else
        {
            SetContext(scene.name == tutorialScene ? PresenceContext.Tutorial : PresenceContext.Menu);
        }
    }
    private void SetContext(PresenceContext context)
    {
        this.context = context;
        hasPendingChanges = true;
    }
    private void OnRunInfoChanged(int mesa, int chico, int handsLeft)
    {
        this.mesa = mesa;
        this.chico = chico;
        this.handsLeft = handsLeft;
        hasPendingChanges = true;
    }
    private void OnMesaStarted(int pointsNeeded, float currentScore)
    {
        this.pointsNeeded = pointsNeeded;
        mesaScore = currentScore;
        hasPendingChanges = true;
    }
    private void OnScoreCalculated(float points, float mult, float total)
    {
        mesaScore = total;
        hasPendingChanges = true;
    }
    private void OnMoneyChanged(int money)
    {
        this.money = money;
        hasPendingChanges = true;
    }
    private void OnPauseChanged(bool isPaused)
    {
        paused = isPaused;
        hasPendingChanges = true;
    }
    private void OnRunWon() => SetContext(PresenceContext.RunWon);
    private void OnRunLost() => SetContext(PresenceContext.RunLost);
    private RichPresence BuildPresence()
    {
        RichPresence presence = new RichPresence
        {
            Assets = new Assets
            {
                LargeImageKey = largeImageKey,
                LargeImageText = largeImageText
            }
        };

        switch (context)
        {
            case PresenceContext.Menu:
                presence.Details = "En el menú principal";
                presence.State = "Preparando la partida";
                break;

            case PresenceContext.Tutorial:
                presence.Details = "Aprendiendo a jugar";
                presence.State = "Tutorial";
                break;

            case PresenceContext.Run:
                string chicoTotal = runData != null ? $"/{runData.chicosNeededToWin}" : "";
                string pauseText = paused ? "En pausa · " : "";
                presence.Details = $"Chico {chico}{chicoTotal} · Mesa {mesa}";
                presence.State = $"{pauseText}{Mathf.RoundToInt(mesaScore)}/{pointsNeeded} pts · {handsLeft} manos · ${money}";
                presence.Timestamps = new Timestamps(runStart);
                break;

            case PresenceContext.RunWon:
                presence.Details = "¡Partida ganada!";
                presence.State = $"Completó {chico} chicos";
                break;

            case PresenceContext.RunLost:
                presence.Details = "Partida perdida";
                presence.State = $"Llegó al chico {chico}, mesa {mesa}";
                break;
        }

        return presence;
    }
    private bool TrySendPresence()
    {
        if (discordManager == null || discordManager.client == null)
            return false;

        discordManager.client.SetPresence(BuildPresence());
        return true;
    }
}