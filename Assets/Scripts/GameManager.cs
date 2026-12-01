using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private enum RunState { Menu, Running, Paused, GameOver, Loading }

    public static GameManager Instance { get; private set; }
    private static bool skipMenu;
    private static bool restartPractice;
    private const string PracticeKey = "Metro.PracticeComplete";

    [Header("Tham chiếu")]
    public PlayerController player;
    public TMP_Text coinText;
    public TMP_Text distanceText;
    public TMP_Text scoreText;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    [Header("Menu và Pause")]
    public GameObject menuPanel;
    public TMP_Text menuBestText;
    public GameObject hudRoot;
    public GameObject pausePanel;
    public GameObject hintRoot;

    [Header("Practice and audio")]
    [SerializeField] private TrackSpawner track;
    [SerializeField] private RunnerPractice practice;
    [SerializeField] private RunnerSettings settings;
    [SerializeField] private RunnerAudio audioPlayer;
    public RunnerAudio Audio => audioPlayer;
    private bool training;
    private bool preparedPractice;

    [Header("Tốc độ")]
    public float baseSpeed = 8f;
    public float maxSpeed = 14f;
    public float acceleration = 0.1f;

    public bool isPlaying => state == RunState.Running;
    private RunState state;
    private int coins;
    private int score;
    private float startZ;
    private float elapsed;
    private int meters;
    private bool uiDirty = true;
    private TMP_Text controlsHint;
    private string keyboardHint;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (hintRoot != null && hintRoot.TryGetComponent(out controlsHint))
            keyboardHint = controlsHint.text;
        startZ = player.transform.position.z;
        player.forwardSpeed = baseSpeed;
        if (menuBestText != null)
            menuBestText.text = $"BEST  {PlayerPrefs.GetInt("BestScore", 0):N0}";

        bool restart = skipMenu;
        bool requestedPractice = restart ? restartPractice : PlayerPrefs.GetInt(PracticeKey, 0) == 0;
        skipMenu = false;
        restartPractice = false;
        if (track == null) track = FindAnyObjectByType<TrackSpawner>();
        PrepareRoute(requestedPractice);
        SetState(restart ? RunState.Running : RunState.Menu);
        UpdateUI();
    }

    public void StartGame()
    {
        BeginFromMenu(PlayerPrefs.GetInt(PracticeKey, 0) == 0);
    }

    public void StartPractice() => BeginFromMenu(true);

    public void OpenSettings()
    {
        if (state == RunState.Menu || state == RunState.Paused) settings?.Open();
    }

    private void BeginFromMenu(bool practiceRequested)
    {
        if (state != RunState.Menu || (settings != null && settings.IsOpen)) return;
        if (preparedPractice != (practiceRequested && track != null && track.HasPracticeRoute))
            PrepareRoute(practiceRequested);
        SetState(RunState.Running);
    }

    private void PrepareRoute(bool practiceRequested)
    {
        preparedPractice = practiceRequested && track != null && track.HasPracticeRoute;
        training = preparedPractice;
        player.forwardSpeed = training ? RunnerPractice.Speed : baseSpeed;
        track?.Prepare(preparedPractice);
    }

    void Update()
    {
        if (controlsHint != null)
        {
            string hint = PlayerController.UsesTouchControls
                ? "SWIPE LEFT / RIGHT TO MOVE     UP TO JUMP     DOWN TO SLIDE"
                : keyboardHint;
            if (controlsHint.text != hint) controlsHint.text = hint;
        }

        Keyboard keyboard = Keyboard.current;
        bool pausePressed = keyboard != null &&
            (keyboard.pKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame);

        if (settings != null && settings.IsOpen)
        {
            if (pausePressed)
            {
                audioPlayer?.Play(RunnerAudio.Cue.Button);
                settings.Close();
            }
            return;
        }

        switch (state)
        {
            case RunState.Menu:
                if (keyboard != null && keyboard.enterKey.wasPressedThisFrame) StartGame();
                return;
            case RunState.Paused:
                if (pausePressed) Resume();
                return;
            case RunState.GameOver:
                if (keyboard != null && keyboard.rKey.wasPressedThisFrame) Restart();
                return;
            case RunState.Loading:
                return;
        }

        if (pausePressed)
        {
            Pause();
            return;
        }

        float playerZ = player.transform.position.z;
        if (training)
        {
            practice?.ShowGuide(playerZ);
            if (playerZ >= RunnerPractice.FinishZ)
            {
                training = false;
                practice?.SetVisible(false);
                PlayerPrefs.SetInt(PracticeKey, 1);
                PlayerPrefs.Save();
                audioPlayer?.Play(RunnerAudio.Cue.PracticeClear);
            }
        }
        else
        {
            elapsed += Time.deltaTime;
            player.forwardSpeed = Mathf.Min(baseSpeed + acceleration * elapsed, maxSpeed);
        }
        UpdateScore();
        if (hintRoot != null && hintRoot.activeSelf && elapsed > 9f)
            hintRoot.SetActive(false);

        if (player.transform.position.y < -5f)
        {
            GameOver();
            return;
        }

        UpdateUI();
    }

    public void Pause()
    {
        if (isPlaying) SetState(RunState.Paused);
    }

    public void Resume()
    {
        if (state == RunState.Paused) SetState(RunState.Running);
    }

    public bool AddCoin(int amount)
    {
        if (!isPlaying) return false;
        coins += amount;
        audioPlayer?.Play(RunnerAudio.Cue.Coin);
        uiDirty = true;
        return true;
    }

    public void GameOver()
    {
        if (!isPlaying) return;

        audioPlayer?.Play(RunnerAudio.Cue.Impact);
        UpdateScore();
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("BestScore", best);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null)
            finalScoreText.text = $"SCORE  {score:N0}\nBEST  {best:N0}";
        SetState(RunState.GameOver);
    }

    public void Restart()
    {
        if (state == RunState.Paused || state == RunState.GameOver) Reload(true);
    }

    public void GoToMenu()
    {
        if (state == RunState.Paused || state == RunState.GameOver) Reload(false);
    }

    private void Reload(bool startImmediately)
    {
        skipMenu = startImmediately;
        restartPractice = startImmediately && training;
        SetState(RunState.Loading);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetState(RunState next)
    {
        state = next;
        settings?.Close();
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        Time.timeScale = isPlaying ? 1f : 0f;
        if (menuPanel != null) menuPanel.SetActive(next == RunState.Menu);
        if (hudRoot != null) hudRoot.SetActive(isPlaying);
        if (pausePanel != null) pausePanel.SetActive(next == RunState.Paused);
        if (gameOverPanel != null) gameOverPanel.SetActive(next == RunState.GameOver);
        if (hintRoot != null) hintRoot.SetActive(isPlaying && !preparedPractice && elapsed <= 9f);
        practice?.SetVisible(isPlaying && training);
        if (isPlaying && training) practice?.ShowGuide(player.transform.position.z);
    }

    private void UpdateScore()
    {
        int newMeters = Mathf.FloorToInt(Mathf.Max(0f, player.transform.position.z - startZ));
        uiDirty |= newMeters != meters;
        meters = newMeters;
        score = meters + coins * 10;
    }

    private void UpdateUI()
    {
        if (!uiDirty) return;
        uiDirty = false;
        if (coinText != null) coinText.text = $"COINS  {coins:N0}";
        if (distanceText != null) distanceText.text = $"{meters:N0} M";
        if (scoreText != null) scoreText.text = $"SCORE  {score:N0}";
    }
}
