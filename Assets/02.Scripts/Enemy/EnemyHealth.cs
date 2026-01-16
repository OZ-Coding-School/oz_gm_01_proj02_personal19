using UnityEngine;
using UnityEngine.UI;


public class EnemyHealth : MonoBehaviour 
{

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("UI")]
    [SerializeField] private bool showHealthBar = true;
    [SerializeField] private Slider healthBarSlider;
    [SerializeField] private Canvas healthBarCanvas;

    [Header("Effects")]
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color damagedColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    private EnemyAdvanced enemyScript;
    private Renderer meshRenderer;

    // 사망 이벤트
    public System.Action OnDeath;
    private void Awake()
    {
        enemyScript = GetComponent<EnemyAdvanced>();
        meshRenderer = GetComponentInChildren<Renderer>();
        currentHealth = maxHealth;

        SetupHealthBar();
    }
    private void Update()
    {
        //체력바가 카메라를 향하도록 설정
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

        if (healthBarSlider == null)
        {
            //자동으로 체력바 생성
            CreateHealthBar();
        }

        UpdateHealthBar();
    }
    private void CreateHealthBar()
    {
        GameObject canvasObj = new GameObject("HealthBarCanvas");
        canvasObj.transform.SetParent(transform);
        canvasObj.transform.localPosition = Vector3.up * 2f;

        healthBarCanvas = canvasObj.AddComponent<Canvas>();
        healthBarCanvas.renderMode = RenderMode.WorldSpace;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10;

        RectTransform canvasRect = canvasObj.AddComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(1, 0.2f);

        GameObject sliderObj = new GameObject("HealthSlider");
        sliderObj.transform.SetParent(canvasObj.transform);

        healthBarSlider = sliderObj.AddComponent<Slider>();
        healthBarSlider.minValue = 0;
        healthBarSlider.maxValue = maxHealth;
        healthBarSlider.value = currentHealth;

        RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
        sliderRect.anchorMin = Vector3.zero;
        sliderRect.anchorMax = Vector3.one;
        sliderRect.sizeDelta = Vector3.zero;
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
            Die();
        }
    }
    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        UpdateHealthBar();
        UpdateVisual();
    }
    private void UpdateHealthBar()
    {
        if(healthBarSlider != null)
        {
            healthBarSlider.value =currentHealth;

            Image fillImage = healthBarSlider.fillRect?.GetComponent<Image>();
            if(fillImage != null)
            {
                float healthPercent = (float)currentHealth / maxHealth;

                if(healthPercent > 0.6f)
                {
                    fillImage.color = normalColor;
                }
                else if(HealthPrecent > 0.3f)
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

        float healthPercent = (float)currentHealth / maxHealth;

        //데미지를 받으면 깜빡임 효과
        StartCoroutine(FlashEffect());
    }
    /// <summary>
    /// 깜박임 효과
    /// </summary>
    private System.Collections.IEnumerator FlashEffect()
    {
        if(meshRenderer == null) yield break;

        Color originalColor = meshRenderer.material.color;
        meshRenderer.material.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        meshRenderer.material.color = originalColor;
    }
    /// <summary>
    /// 사망
    /// </summary>
    private void Die()
    {
        //사망 이펙트
        if(deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        // 적 제거
        if(enemyScript != null)
        {
            enemyScript.Die();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    /// <summary>
    /// 즉사
    /// </summary>
    public void InstantKill()
    {
        currentHealth = 0;
        Die();
    }

    /// <summary>
    /// 최대 체력 설정(스폰시)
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
    /// 체력바 표시/ 숨김
    /// </summary>
    public void ShowHealthBar(bool show)
    {
        if(healthBarCanvas != null)
        {
            healthBarCanvas.gameObject.SetActive(show);
        }
    }

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public float HealthPrecent => (float)currentHealth / maxHealth;
    public bool IsAlive => currentHealth > 0;
}