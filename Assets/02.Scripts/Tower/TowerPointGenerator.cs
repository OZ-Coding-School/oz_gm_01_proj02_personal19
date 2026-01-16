using UnityEngine;

public enum PointGenerationType
{
    None,       // 골드 생성 안함
    Passive,    // 시간당 자동 생성
    PerKill,    // 적 처치 시 추가 골드
    Both        // 둘다
}

public class TowerPointGenerator : MonoBehaviour
{
    [Header("Point Generation Settings")]
    [SerializeField] private PointGenerationType generationType = PointGenerationType.Passive;

    [Header("Passive Generation")]
    [Tooltip("포인트 생성 간격 (초)")]
    [SerializeField] private float generationInterval = 5f;

    [Tooltip("생성 간격 마다 주는 골드")]
    [SerializeField] private int pointPerInterval = 10;

    [Header("Kill Bonus")]
    [Tooltip("적 처치시 추가 골드 (%)")]
    [Range(0f, 100)]
    [SerializeField] private int killBonusPercent = 10;

    [Header("Upgrade")]
    [Tooltip("현재 업그레이드 레벨")]
    [SerializeField] private int upgradeLevel = 0;

    [Tooltip("레벨당 골드 증가량")]
    [SerializeField] private int pointIncreadePerLevel = 5;

    [Header("State")]
    private float nextGenerationTime;
    private int totalPointGenrated = 0;
    private bool isActive = true;

    [Header("Visual")]
    [SerializeField] private GameObject pointEffectPrefab;
    [SerializeField] private Transform effectSpawnPoint;

    private Tower towerComponent;

    private void Start()
    {
        towerComponent = GetComponent<Tower>();
        nextGenerationTime = Time.time + generationInterval;

        if(effectSpawnPoint == null)
        {
            effectSpawnPoint = transform;
        }
    }
    private void Update()
    {
        if (!isActive || generationType == PointGenerationType.None) return;

        if((generationType == PointGenerationType.Passive || generationType == PointGenerationType.Both)
            && Time.time >= nextGenerationTime)
        {
            GeneratePoint();
            nextGenerationTime += Time.time + generationInterval;
        }
    }
    /// <summary>
    /// 포인트 생성
    /// </summary>
    private void GeneratePoint()
    {
        int pointAmount = CalculatePointAmount();
        
        if(GameManager.Instance != null)
        {
            GameManager.Instance.AddPoint(pointAmount);
        }

        totalPointGenrated += pointAmount;

        ShowPointEffect();
    }

    /// <summary>
    /// 생성할 포인트 계산
    /// </summary>
    private int CalculatePointAmount()
    {
        int baseAmount = pointPerInterval;
        int upgradeBonus = upgradeLevel * pointIncreadePerLevel;

        return baseAmount + upgradeBonus;
    }

    /// <summary>
    /// 적 처치시 보너스 포인트(Tower에서 호출)
    /// </summary>
    public void OnEnemyKilled(int baseReward)
    {
        if (generationType != PointGenerationType.PerKill && generationType != PointGenerationType.Both)
            return;

        int bonusPoint = Mathf.RoundToInt(baseReward * killBonusPercent / 100f);

        if(bonusPoint > 0 && GameManager.Instance != null)
        {
            GameManager.Instance.AddPoint(bonusPoint);
            totalPointGenrated += bonusPoint;

            Debug.Log($"Tower kill bonus + {bonusPoint} point");
        }
    }

    /// <summary>
    /// 포인트 생성 이펙트
    /// </summary>
    private void ShowPointEffect()
    {
        if(pointEffectPrefab != null)
        {
            GameObject effect = Instantiate(pointEffectPrefab, effectSpawnPoint.position, Quaternion.identity);
            Destroy(effect, 2f);
        }
    }

    /// <summary>
    /// 업그레이드
    /// </summary>
    public bool IsUpgrade(int cost)
    {
        if(GameManager.Instance != null && GameManager.Instance.SpendPoint(cost))
        {
            upgradeLevel++;
            Debug.Log($"Tower upgraded to level {upgradeLevel}");
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 포인트 생성 활성화/ 비활성화
    /// </summary>
    public void SetActive(bool active)
    {
        isActive = active;
    }

    /// <summary>
    /// 생성 간격 변경
    /// </summary>
    public void SetGenrationInterval(int interval)
    {
        generationInterval = Mathf.Max(0.1f, interval);
    }

    /// <summary>
    /// 생성량 변경
    /// </summary>
    public void SetPointPerInterval(int amount)
    {
        pointPerInterval = Mathf.Max(1, amount);
    }

    public int TotalPointGenerated => totalPointGenrated;
    public int CurrentGoldPerInterval => CalculatePointAmount();
    public int UpgradeLevel => upgradeLevel;
    public float TimeUntilNextGenration => Mathf.Max(0, nextGenerationTime - Time.time);
    public bool IsActive => isActive;
}