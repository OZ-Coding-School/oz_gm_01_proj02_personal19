using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TowerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private int currentHealth;

    [Header("UI")]
    [SerializeField] private bool showHealthBar = true;
    [SerializeField] private Slider healthBarSlider;
    [SerializeField] private Canvas healthBarCanvas;

    [Header("Effects")]
    [SerializeField] private GameObject destroyEffectPrefab;
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color damagedColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    private Tower towerScript;
    private Renderer meshRenderer;

    private void Awake()
    {
        towerScript = GetComponent<Tower>();
        meshRenderer =GetComponentInChildren<Renderer>();
        currentHealth = maxHealth;

        SetupHealthBar();
    }
    private void Update()
    {
        // 체력바가 카메라를 향하도록
        if(healthBarCanvas != null && Camera.main != null)
        {
            healthBarCanvas.transform.LookAt(Camera.main.transform);
            healthBarCanvas.transform.Rotate(0, 180, 0);
        }
    }

    /// <summary>
    /// 체력바 설정
    /// </summary>
    private void SetupHealthBar()
    {
        if (!showHealthBar) return;

        if(healthBarSlider == null)
        {
            CreateHealthBar();
        }
        UpdateHealthBar();
    }

    /// <summary>
    /// 체력바 자동 생성
    /// </summary>
    private void CreateHealthBar()
    {
        GameObject canvasObj = new GameObject("TowerHealthBarCanvas");
        canvasObj.transform.SetParent(transform);
        canvasObj.transform.localPosition = Vector3.up * 3f;

        healthBarCanvas = canvasObj.AddComponent<Canvas>();
        healthBarCanvas.renderMode = RenderMode.WorldSpace;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(1.5f, 0.3f);

        // Silder 생성
        GameObject sliderObj = new GameObject("HealthSlider");
        sliderObj.transform.SetParent(canvasObj.transform);

        healthBarSlider = sliderObj.AddComponent<Slider>();
        healthBarSlider.minValue = 0;
        healthBarSlider.maxValue = maxHealth;
        healthBarSlider.value = currentHealth;

        RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
        sliderRect.anchorMin = Vector2.zero;
        sliderRect.anchorMax = Vector2.zero;
        sliderRect.sizeDelta = Vector2.zero;
    }

    /// <summary>
    /// 데미지 받기
    /// </summary>
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        UpdateHealthBar();
        UpdateVisual();

        if(currentHealth <= 0)
        {
            DestroyTower();
        }
    }

    /// <summary>
    /// 회목
    /// </summary>
    private void Repair(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        UpdateHealthBar();
        UpdateVisual();
    }

    /// <summary>
    /// 체력바 업데이트
    /// </summary>
    private void UpdateHealthBar()
    {
        if(healthBarSlider != null)
        {
            healthBarSlider.value =currentHealth;

            // 체력바 색상 변경
            Image fillImage = healthBarSlider.fillRect?.GetComponent<Image>();
            if(fillImage != null)
            {
                float healthPercent = (float)currentHealth / maxHealth;

                if(healthPercent > 0.6f)
                {
                    fillImage.color = normalColor;
                }
                else if(healthPercent > 0.3f)
                {
                    fillImage.color = damagedColor;
                }
                else
                {
                    fillImage.color = criticalColor;
                }
            }
        }
    }

    /// <summary>
    /// 시각적 효과 업데이트
    /// </summary>
    private void UpdateVisual()
    {
        if (meshRenderer == null) return;

        // 데미지를 받으면 깜짝임 효과
        StartCoroutine(FlashEffect());
    }

    /// <summary>
    /// 깜짝임 효과
    /// </summary>
    private IEnumerator FlashEffect()
    {
        if(meshRenderer == null) yield break;

        Color originalColor = meshRenderer.material.color;
        meshRenderer.material.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        meshRenderer.material.color = originalColor;
    }

    /// <summary>
    /// 최대 체력 설정
    /// </summary>
    private void DestroyTower()
    {
        // 파괴 이펙트
        if(destroyEffectPrefab != null)
        {
            Instantiate(destroyEffectPrefab, transform.position, Quaternion.identity);
        }

        Debug.Log($"Tower destoryed at {transform.position}");

        // 타워 풀로 반환
        TowerPoolManager manager = FindObjectOfType<TowerPoolManager>();
        if(manager != null && towerScript != null)
        {
            manager.ReturnTower(towerScript);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 최대 체력 설정
    /// </summary>
    public void SetMaxHealth(int newMaxHealth)
    {
        maxHealth = newMaxHealth;
        currentHealth = maxHealth;

        if(healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
        }

        UpdateHealthBar();
    }

    /// <summary>
    /// 체력바 표시/숨김
    /// </summary>
    public void ShowHealthBar(bool show)
    {
        if(healthBarCanvas != null)
        {
            healthBarCanvas.gameObject.SetActive(show);
        }
    }

    /// <summary>
    /// 완전 수리
    /// </summary>
    public void FullRepair()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        UpdateVisual();
    }

    // Getter
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public float HealthPercent => (float)currentHealth / maxHealth;
    public bool IsAlive => currentHealth > 0;
}
