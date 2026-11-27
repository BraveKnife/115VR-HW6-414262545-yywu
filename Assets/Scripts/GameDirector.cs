using TMPro;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("UI 元件")]
    public TMP_Text scoreText;
    public TMP_Text timerText;

    [Header("遊戲設定")]
    public float gameDuration = 60f;
    public int appleScore = 10;
    public int bombPenalty = 10;

    [Header("難度曲線設定（隨時間逐步提升難度）")]
    [Tooltip("物件掉落速度起點")]
    public float minSpeed = 0.25f;
    [Tooltip("物件掉落速度終點")]
    public float maxSpeed = 5f;

    [Tooltip("物件產生間隔起點（秒，越大越慢）")]
    public float startInterval = 1.2f;
    [Tooltip("物件產生間隔終點（秒，越小越快）")]
    public float endInterval = 0.5f;

    [Range(0f, 1f)]
    [Tooltip("炸彈比例起點")]
    public float startBombRate = 0.3f;
    [Range(0f, 1f)]
    [Tooltip("炸彈比例終點")]
    public float endBombRate = 0.6f;

    [Header("關聯物件")]
    public ItemFactory itemFactory;

    private int score = 0;
    private float timeRemaining;
    private bool isGameOver = false;
    private float logTimer = 0f;

    public bool IsGameOver => isGameOver;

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
        score = 0;
        timeRemaining = gameDuration;
        isGameOver = false;

        if (itemFactory == null)
        {
            itemFactory = FindFirstObjectByType<ItemFactory>();
        }

        UpdateDifficulty();
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateDifficulty();
            UpdateUI();
            EndGame();
            return;
        }

        UpdateDifficulty();
        UpdateUI();
    }

    private void UpdateDifficulty()
    {
        if (itemFactory == null || gameDuration <= 0f) return;

        // 進度從 0（開局）慢慢推進到 1（時間結束）
        float progress = 1f - Mathf.Clamp01(timeRemaining / gameDuration);

        // 1. 物件掉落速度：0.25 -> 5
        itemFactory.speed = Mathf.Lerp(minSpeed, maxSpeed, progress);

        // 2. 物件產生間隔：1.2 -> 0.5（生成頻率加快）
        itemFactory.interval = Mathf.Lerp(startInterval, endInterval, progress);

        // 3. 炸彈比例：0.3 -> 0.6（炸彈機率提高）
        itemFactory.bombRate = Mathf.Lerp(startBombRate, endBombRate, progress);

        logTimer += Time.deltaTime;
        if (logTimer >= 1f)
        {
            logTimer = 0f;
            Debug.Log($"難度更新 | Speed: {itemFactory.speed:F2}, Interval: {itemFactory.interval:F2}, BombRate: {itemFactory.bombRate:F2}");
        }
    }

    public void AddScore(int delta)
    {
        if (isGameOver) return;
        score += delta;
        UpdateUI();
    }

    public void CatchApple()
    {
        AddScore(appleScore);
    }

    public void CatchBomb()
    {
        AddScore(-bombPenalty);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }

        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";
        }
    }

    private void EndGame()
    {
        isGameOver = true;
        if (itemFactory != null)
        {
            itemFactory.StopSpawning();
        }
        Debug.Log($"時間到！最終分數：{score}");
    }
}