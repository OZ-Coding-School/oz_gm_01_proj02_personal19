using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance => instance;

    [Header("Player Resources")]
    [SerializeField] private int currentPoint = 0;
    [SerializeField] private int currentLives = 10;
    public int maxScore = 9;
    public int currentScore = 0;

    [Header("Game State")]
    [SerializeField] private bool isGamePaused = false;
    [SerializeField] private bool isGameOver = false;

    [Header("Events")]
    public UnityEvent<int> OnPointChanged;
    public UnityEvent<int> OnLivesChanged;
    public UnityEvent<int> OnScoreChanged;
    public UnityEvent OnGameOver;
    public UnityEvent Onvictory;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        OnPointChanged?.Invoke(currentPoint);
        OnLivesChanged?.Invoke(currentLives);
        OnScoreChanged?.Invoke(currentScore);
    }

    #region Point Management

    /// <summary>
    /// 포인트 추가
    /// </summary>
    public void AddPoint(int amount)
    {
        if (amount <= 0) return;

        currentPoint += amount;
        OnPointChanged.Invoke(currentPoint);

        Debug.Log($"Gold + {amount} (Total :{currentPoint})");
    }

    /// <summary>
    /// 포인트 사용
    /// </summary>
    public bool SpendPoint(int amount)
    {
        if (amount <= 0) return false;

        if (currentPoint >= amount)
        {
            currentPoint -= amount;
            OnPointChanged?.Invoke(currentPoint);

            Debug.Log($"Points -{amount} (Total: {currentPoint}");
            return true;
        }
        return false;
    }

    /// <summary>
    /// 포인트 설정
    /// </summary>
    public void SetPoint(int amount)
    {
        currentPoint = Mathf.Max(0, amount);
        OnPointChanged?.Invoke(currentPoint);
    }

    /// <summary>
    /// 포인트 확인
    /// </summary>
    public bool HasPoint(int amount)
    {
        return currentPoint >= amount;
    }
    #endregion

    #region Lives Management

    /// <summary>
    /// 라이프 감소
    /// </summary>
    public void DamagePlayer(int damage)
    {
        if(damage <= 0 || isGameOver) return;

        currentLives -= damage;
        currentLives = Mathf.Max(0, currentLives);

        OnLivesChanged?.Invoke(currentLives);

        Debug.Log($"Lives -{damage} (Remainging: {currentLives}");

        if(currentLives <= 0)
        {
            TriggerGameOver();
        }
    }

    /// <summary>
    /// 라이프 회복
    /// </summary>
    public void HealPlayer(int amount)
    {
        if (amount <= 0) return;

        currentLives += amount;
        OnLivesChanged?.Invoke(currentLives);

        Debug.Log($"Lives + {amount} (Total: {currentLives})");
    }

    /// <summary>
    /// 라이프 설정
    /// </summary>
    public void SetLives(int amount)
    {
        currentLives = Mathf.Max(0, amount);
        OnLivesChanged?.Invoke(currentLives);
    }
    #endregion

    #region Score Management

    /// <summary>
    /// 점수 추가
    /// </summary>
    public void AddScore(int points)
    {
        if (points <= 0) return;

        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);

        Debug.Log($"Score + {points} (Total: {currentScore}");
    }

    /// <summary>
    /// 점수 설정
    /// </summary>
    public void SetScore(int points)
    {
        currentScore = Mathf.Max(0, points);
        OnScoreChanged?.Invoke(currentScore);
    }

    #endregion

    #region Game State

    /// <summary>
    /// 게임 일시정지
    /// </summary>
    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
        Debug.Log("Game Paused");
    }

    /// <summary>
    /// 게임 재개
    /// </summary>
    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;
        Debug.Log("Game Resumed");
    }

    /// <summary>
    /// 게임 오버
    /// </summary>
    private void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log("Game Over");

        OnGameOver?.Invoke();

        Time.timeScale = 0f;
    }

    /// <summary>
    /// 승리
    /// </summary>
    private void TriggerVictory()
    {
        if(isGameOver) return;

        Debug.Log("Victory");

        Onvictory?.Invoke();
    }

    /// <summary>
    /// 게임 재시작
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isGamePaused = false;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
    }
    #endregion

    public int CurrentPoint => currentPoint;
    public int CurrentLives => currentLives;
    public int CurrentScore => currentScore;
    public bool IsGamePaused => isGamePaused;
    public bool IsGameOver => isGameOver;
}