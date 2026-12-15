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

    public static DiscordPresenceManager Instance { get; private set; }

    private PresenceContext _context = PresenceContext.Menu;
    private DateTime _runStart = DateTime.UtcNow;
    private int chico;
    private int mesa;
    private int handsLeft;
    private int pointsNeeded;
    private float mesaScore;
    private int money;
    private bool paused;

    private bool dirty = true;
    private float nextUpdateTime;

    // Create a prefab in Resources with this script attached, and it will be instantiated automatically when the game starts.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
            return;

        DiscordPresenceManager prefab = Resources.Load<DiscordPresenceManager>(ResourcesName);
        if (prefab == null)
        {
            Debug.LogWarning($"[Discord] No se encontró el prefab '{ResourcesName}' en una carpeta Resources.");
            return;
        }

        Instantiate(prefab);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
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
        if (Instance == this)
            Instance = null;
    }

    // Discord limits the frequency of updates: it is marked "dirty" and sent at most every X seconds.
    private void Update()
    {
        if (!dirty || Time.unscaledTime < nextUpdateTime)
            return;

        if (!TrySendPresence())
            return;

        dirty = false;
        nextUpdateTime = Time.unscaledTime + minSecondsBetweenUpdates;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        paused = false;

        if (scene.name == gameScene)
        {
            _context = PresenceContext.Run;
            _runStart = DateTime.UtcNow;
            chico = 0;
            mesa = 0;
            handsLeft = 0;
            pointsNeeded = 0;
            mesaScore = 0;
            money = 0;
        }
        else if (scene.name == tutorialScene)
        {
            _context = PresenceContext.Tutorial;
        }
        else
        {
            _context = PresenceContext.Menu;
        }

        dirty = true;
    }

    private void OnRunInfoChanged(int mesa, int chico, int handsLeft)
    {
        this.mesa = mesa;
        this.chico = chico;
        this.handsLeft = handsLeft;
        dirty = true;
    }

    private void OnMesaStarted(int pointsNeeded, float currentScore)
    {
        this.pointsNeeded = pointsNeeded;
        mesaScore = currentScore;
        dirty = true;
    }

    private void OnScoreCalculated(float points, float mult, float total)
    {
        mesaScore = total;
        dirty = true;
    }

    private void OnMoneyChanged(int money)
    {
        this.money = money;
        dirty = true;
    }

    private void OnPauseChanged(bool isPaused)
    {
        paused = isPaused;
        dirty = true;
    }

    private void OnRunWon()
    {
        _context = PresenceContext.RunWon;
        dirty = true;
    }

    private void OnRunLost()
    {
        _context = PresenceContext.RunLost;
        dirty = true;
    }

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

        switch (_context)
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
                presence.Details = $"Chico {chico}{chicoTotal} · Mesa {mesa}";
                presence.State = $"{(paused ? "En pausa · " : "")}{Mathf.RoundToInt(mesaScore)}/{pointsNeeded} pts · {handsLeft} manos · ${money}";
                presence.Timestamps = new Timestamps(_runStart);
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

    // [Depende del paquete de Discord] si la api cambia, hay que actualizar esta función.
    private bool TrySendPresence()
    {
        if (discordManager == null || discordManager.client == null)
            return false;

        discordManager.client.SetPresence(BuildPresence());
        return true;
    }
}