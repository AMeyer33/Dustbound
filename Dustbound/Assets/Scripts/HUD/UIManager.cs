using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject hudPanel;
    public GameObject pauseMenuPanel;
    public GameObject levelEndPanel;

    [Header("Top-Left: EXP & Level")]
    public GameObject expContainer;
    public Slider expSlider;
    public TMP_Text levelText;
    public TMP_Text expText;
    public TMP_Text lastExpGainedText;
    public string levelPrefix = "LVL ";

    [Header("Top-Right: Score & Decay")]
    public TMP_Text scoreText;
    public int startingScore = 1000;
    public float scoreDrainPerSecond = 5f;
    public bool drainScoreOverTime = true;

    [Header("End-of-Level Score -> EXP")]
    [Tooltip("Score divided by this value becomes EXP at level end (e.g., 10 means 450 score = 45 EXP).")]
    public float scoreToExpDivisor = 10f;
    public int minimumExpOnClear = 10;

    [Header("Scene Transition")]
    public bool loadNextSceneOnComplete = true;
    public string nextSceneName = "";
    public float sceneLoadDelay = 1.5f;

    [Header("Optional Labels")]
    public TMP_Text statusText;
    public TMP_Text levelSummaryText;

    [Header("Progression Settings")]
    public int startingLevel = 1;
    public int startingExpToNextLevel = 100;
    public float expGrowthMultiplier = 1.25f;
    public float barSmoothSpeed = 10f;

    [Header("Debug Test Keys (Optional)")]
    public bool enableLevelEndTestKey = true;

    [Header("State")]
    public bool isPaused { get; private set; }
    public bool isLevelEnded { get; private set; }

    public int CurrentLevel { get; private set; }
    public int CurrentExp { get; private set; }
    public int ExpToNextLevel { get; private set; }
    public int LastExpGained { get; private set; }
    public int CurrentScore { get; private set; }

    private float targetExpFill;
    private float exactScore;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        isLevelEnded = false;
        ApplyPauseState(false);
        if (levelEndPanel != null) levelEndPanel.SetActive(false);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Time.timeScale = 1f;
    }

    void Start()
    {
        isLevelEnded = false;
        ApplyPauseState(false);
        SetExpBarVisible(true);
        ResetProgression();
        SetScore(startingScore);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLevelEnded = false;
        drainScoreOverTime = true;
        ApplyPauseState(false);
        SetExpBarVisible(true);
        if (levelEndPanel != null) levelEndPanel.SetActive(false);
        SetScore(startingScore);
        RefreshExpUI();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !isLevelEnded)
        {
            TogglePause();
        }

        if (!isPaused && !isLevelEnded)
        {
            if (drainScoreOverTime && exactScore > 0f && scoreDrainPerSecond > 0f)
            {
                exactScore = Mathf.Max(0f, exactScore - scoreDrainPerSecond * Time.deltaTime);
                int roundedScore = Mathf.FloorToInt(exactScore);
                if (roundedScore != CurrentScore)
                {
                    CurrentScore = roundedScore;
                    UpdateScoreDisplay();
                }
            }

            if (enableLevelEndTestKey && Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame)
            {
                CompleteLevel();
            }
        }

        if (expSlider != null)
        {
            expSlider.value = Mathf.Lerp(expSlider.value, targetExpFill, Time.deltaTime * barSmoothSpeed);
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!Application.isPlaying && levelText != null)
        {
            int previewLevel = Mathf.Max(1, startingLevel);
            levelText.text = $"{levelPrefix}{previewLevel}";
        }
    }
#endif

    // --- PAUSE & LEVEL END ---

    public void TogglePause()
    {
        SetPaused(!isPaused);
    }

    public void SetPaused(bool pause)
    {
        ApplyPauseState(pause);
    }

    private void ApplyPauseState(bool pause)
    {
        isPaused = pause;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(isPaused);

        if (hudPanel != null && !isLevelEnded)
            hudPanel.SetActive(!isPaused);
    }

    public int CalculateExpFromScore(int finalScore)
    {
        float safeDivisor = Mathf.Max(0.01f, scoreToExpDivisor);
        int converted = Mathf.FloorToInt(Mathf.Max(0, finalScore) / safeDivisor);
        return Mathf.Max(minimumExpOnClear, converted);
    }

    public void CompleteLevel()
    {
        if (isLevelEnded) return;

        isLevelEnded = true;
        drainScoreOverTime = false;

        int earnedExp = CalculateExpFromScore(CurrentScore);
        AddExp(earnedExp);

        SetExpBarVisible(true);

        if (levelSummaryText != null)
            levelSummaryText.text = $"FINAL SCORE: {CurrentScore:N0}\nEXP GAINED: +{earnedExp}\nLEVEL: {CurrentLevel}";

        if (levelEndPanel != null)
            levelEndPanel.SetActive(true);

        if (loadNextSceneOnComplete)
        {
            StartCoroutine(LoadNextSceneAfterDelay());
        }
    }

    private IEnumerator LoadNextSceneAfterDelay()
    {
        if (sceneLoadDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(sceneLoadDelay);
        }

        Time.timeScale = 1f;

        if (!string.IsNullOrWhiteSpace(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
            else
            {
                SceneManager.LoadScene(0);
            }
        }
    }

    public void SetExpBarVisible(bool visible)
    {
        if (expContainer != null)
        {
            expContainer.SetActive(visible);
            return;
        }

        if (expSlider != null) expSlider.gameObject.SetActive(visible);
        if (levelText != null) levelText.gameObject.SetActive(visible);
        if (expText != null) expText.gameObject.SetActive(visible);
        if (lastExpGainedText != null) lastExpGainedText.gameObject.SetActive(visible);
    }

    public void ResumeGame()
    {
        SetPaused(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // --- EXP & LEVEL ---

    public void ResetProgression()
    {
        CurrentLevel = Mathf.Max(1, startingLevel);
        CurrentExp = 0;
        LastExpGained = 0;
        ExpToNextLevel = Mathf.Max(1, startingExpToNextLevel);
        targetExpFill = 0f;

        if (expSlider != null)
            expSlider.value = 0f;

        if (lastExpGainedText != null)
            lastExpGainedText.text = "+0 XP";

        RefreshExpUI();
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;

        LastExpGained = amount;
        CurrentExp += amount;

        while (CurrentExp >= ExpToNextLevel)
        {
            CurrentExp -= ExpToNextLevel;
            CurrentLevel++;
            ExpToNextLevel = Mathf.RoundToInt(ExpToNextLevel * expGrowthMultiplier);
        }

        if (lastExpGainedText != null)
            lastExpGainedText.text = $"+{LastExpGained} XP";

        RefreshExpUI();
    }

    private void RefreshExpUI()
    {
        targetExpFill = Mathf.Clamp01((float)CurrentExp / ExpToNextLevel);

        if (levelText != null)
            levelText.text = $"{levelPrefix}{CurrentLevel}";

        if (expText != null)
            expText.text = $"{CurrentExp} / {ExpToNextLevel} XP";
    }

    // --- SCORE ---

    public void AddScore(int points)
    {
        SetScore(CurrentScore + points);
    }

    public void SubtractScore(int points)
    {
        SetScore(CurrentScore - points);
    }

    public void SetScore(int value)
    {
        exactScore = Mathf.Max(0f, value);
        CurrentScore = Mathf.FloorToInt(exactScore);
        UpdateScoreDisplay();
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"SCORE  {CurrentScore:N0}";
    }

    public void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}