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

    [Header("Nhân vật và bộ đếm")]
    public PlayerController player;
    public TMP_Text coinText;
    public TMP_Text distanceText;
    public TMP_Text scoreText;
    [Header("Màn hình kết thúc")]
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    [Header("Menu và màn hình tạm dừng")]
    public GameObject menuPanel;
    public TMP_Text menuBestText;
    public GameObject hudRoot;
    public GameObject pausePanel;
    public GameObject hintRoot;

    [Header("Đường chạy, ga tập và âm thanh")]
    [SerializeField] private TrackSpawner track;
    [SerializeField] private RunnerPractice practice;
    [SerializeField] private RunnerSettings settings;
    [SerializeField] private RunnerAudio audioPlayer;
    public RunnerAudio Audio => audioPlayer;
    private bool training;
    private bool preparedPractice;
    private float practiceClearUntil = -1f;
    private bool SettingsOpen => settings != null && settings.IsOpen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRunState()
    {
        Instance = null;
        skipMenu = false;
        restartPractice = false;
    }

    [Header("Vật phẩm hỗ trợ")]
    [SerializeField] private TMP_Text powerUpText;
    private float shieldUntil;
    private float doubleCoinsUntil;
    private int displayedShield = -1;
    private int displayedDoubleCoins = -1;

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
            menuBestText.text = $"KỶ LỤC  {PlayerPrefs.GetInt("BestScore", 0):N0}";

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
        if (state != RunState.Menu || SettingsOpen) return;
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
                ? "VUỐT NGANG ĐỔI LÀN    LÊN ĐỂ NHẢY    XUỐNG ĐỂ TRƯỢT"
                : keyboardHint;
            if (controlsHint.text != hint) controlsHint.text = hint;
        }

        Keyboard keyboard = Keyboard.current;
        bool pausePressed = keyboard != null &&
            (keyboard.pKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame);

        if (SettingsOpen)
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
                practiceClearUntil = Time.time + 3f;
                practice?.ShowComplete();
                PlayerPrefs.SetInt(PracticeKey, 1);
                PlayerPrefs.Save();
                audioPlayer?.Play(RunnerAudio.Cue.PracticeClear);
            }
        }
        else
        {
            if (practiceClearUntil >= 0f && Time.time >= practiceClearUntil)
            {
                practiceClearUntil = -1f;
                practice?.SetVisible(false);
            }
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

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) Pause();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Pause();
    }

    public void Pause()
    {
        if (isPlaying) SetState(RunState.Paused);
    }

    public void Resume()
    {
        if (state == RunState.Paused && !SettingsOpen) SetState(RunState.Running);
    }

    public bool AddCoin(int amount)
    {
        if (!isPlaying) return false;
        coins += amount * (doubleCoinsUntil > Time.time ? 2 : 1);
        audioPlayer?.Play(RunnerAudio.Cue.Coin);
        uiDirty = true;
        return true;
    }

    public bool ActivatePowerUp(RunnerPowerUp.Kind kind, float duration)
    {
        if (!isPlaying || training || duration <= 0f) return false;

        switch (kind)
        {
            case RunnerPowerUp.Kind.Shield:
                shieldUntil = Mathf.Max(shieldUntil, Time.time + duration);
                break;
            case RunnerPowerUp.Kind.DoubleCoins:
                doubleCoinsUntil = Mathf.Max(doubleCoinsUntil, Time.time + duration);
                break;
            default:
                return false;
        }

        audioPlayer?.Play(RunnerAudio.Cue.PracticeClear);
        UpdatePowerUpUI();
        return true;
    }

    public bool HitObstacle()
    {
        if (!isPlaying) return false;
        if (shieldUntil <= Time.time)
        {
            GameOver();
            return false;
        }

        shieldUntil = 0f;
        audioPlayer?.Play(RunnerAudio.Cue.Impact);
        UpdatePowerUpUI();
        return true;
    }

    private void UpdatePowerUpUI()
    {
        if (powerUpText == null) return;

        int shield = Mathf.Max(0, Mathf.CeilToInt(shieldUntil - Time.time));
        int doubleCoins = Mathf.Max(0, Mathf.CeilToInt(doubleCoinsUntil - Time.time));
        if (displayedShield == shield && displayedDoubleCoins == doubleCoins) return;

        displayedShield = shield;
        displayedDoubleCoins = doubleCoins;
        powerUpText.transform.parent.gameObject.SetActive(shield > 0 || doubleCoins > 0);
        if (shield > 0 && doubleCoins > 0)
            powerUpText.text = $"<color=#83ECE9>KHIÊN {shield} giây</color>    <color=#FFD36C>XU ×2 {doubleCoins} giây</color>";
        else if (shield > 0)
            powerUpText.text = $"<color=#83ECE9>KHIÊN {shield} giây</color>";
        else if (doubleCoins > 0)
            powerUpText.text = $"<color=#FFD36C>XU ×2 {doubleCoins} giây</color>";
    }

    public void GameOver()
    {
        if (!isPlaying) return;

        audioPlayer?.Play(RunnerAudio.Cue.Impact);
        UpdateScore();
        int previousBest = PlayerPrefs.GetInt("BestScore", 0);
        bool newBest = !PlayerPrefs.HasKey("BestScore") || score > previousBest;
        if (newBest)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
        }

        if (finalScoreText != null)
        {
            int best = Mathf.Max(previousBest, score);
            string result = newBest ? "KỶ LỤC CÁ NHÂN MỚI" :
                score == best ? "HÒA KỶ LỤC  ·  THÊM 1 ĐIỂM ĐỂ VƯỢT" :
                $"{(long)best - score + 1:N0} ĐIỂM NỮA ĐỂ PHÁ KỶ LỤC";
            finalScoreText.text = $"ĐIỂM  {score:N0}    KỶ LỤC  {best:N0}\n<size=76%>{result}</size>";
        }
        SetState(RunState.GameOver);
    }

    public void Restart()
    {
        if (!SettingsOpen && (state == RunState.Paused || state == RunState.GameOver)) Reload(true);
    }

    public void GoToMenu()
    {
        if (!SettingsOpen && (state == RunState.Paused || state == RunState.GameOver)) Reload(false);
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
        if (state != RunState.Menu || SettingsOpen) return;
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
        practice?.SetVisible(isPlaying && (training || practiceClearUntil > Time.time));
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
        UpdatePowerUpUI();
        if (!uiDirty) return;
        uiDirty = false;
        if (coinText != null) coinText.text = $"XU  {coins:N0}";
        if (distanceText != null) distanceText.text = $"{meters:N0} m";
        if (scoreText != null) scoreText.text = $"ĐIỂM  {score:N0}";
    }
}
