using UnityEngine;

public class Obstacle : MonoBehaviour, IPoolable
{
    [Header("Obstacle Settings")]
    [SerializeField] private string obstacleName = "Wall";
    [SerializeField] private int buildCost = 50;
    [SerializeField] private int sellValue = 25;

    [Header("Health Settings")]
    [SerializeField] private bool isDestructible = false;
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Visual")]
    [SerializeField] private Renderer meshRenderer;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material damagedMaterial;

    private Vector2Int gridPosition;
    private GridMap gridMap;
    private bool isActive;

    public bool IsActive => isActive;
    public GameObject GameObject => gameObject;

    void Start()
    {
        if(meshRenderer == null)
        {
            meshRenderer = GetComponent<Renderer>();
        }
    }

    public void Initialize(Vector2Int gridPos, GridMap map)
    {
        gridPosition = gridPos;
        gridMap = map;
        currentHealth = maxHealth;

        if(gridMap != null)
        {
            gridMap.SetWalkable(gridMap.GetWorldPosition(gridPos.x, gridPos.y), false);
        }

        UpdateVisual();
    }

    public void TakeDamage(int damage)
    {
        if (!isDestructible) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);


    }
    public void Destroy()
    {
        if(gridMap != null)
        {
            gridMap.SetWalkable(gridMap.GetWorldPosition(gridPosition.x, gridPosition.y), true);
        }

        ObstaclePoolManager manager = FindFirstObjectByType<ObstaclePoolManager>();

        if (manager != null)
        {
            manager.ReturnObstacle(this);
        }
        else
        {
            GameObject.Destroy(gameObject);
        }
    }
    private void UpdateVisual()
    {
        if (meshRenderer == null || !isDestructible) return;

        float healthPercent = (float)currentHealth / maxHealth;

        if(healthPercent < 0.5f && damagedMaterial != null)
        {
            meshRenderer.material = damagedMaterial;
        }
        else if(normalMaterial != null)
        {
            meshRenderer.material = normalMaterial;
        }

        Color color = Color.Lerp(Color.red, Color.white, healthPercent);
        meshRenderer.material.color = color;
    }

    /// <summary>
    /// 완전 수리
    /// </summary>
    public void Repair(int amout)
    {
        if(!isDestructible) return;

        currentHealth += amout;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateVisual();
    }

    public void FullRepair()
    {
        currentHealth = maxHealth;
        UpdateVisual();
    }
    public void OnSpawn()
    {
        isActive =true;
        currentHealth = maxHealth;
        UpdateVisual();
    }
    public void OnDespawn()
    {
        isActive=false;

        //그리드에서 제거
        if(gridMap != null)
        {
            gridMap.SetWalkable(gridMap.GetWorldPosition(gridPosition.x, gridPosition.y), true);
        }
    }
    public string ObstacleName => obstacleName;
    public int BuildCost => buildCost;
    public int SellValue => sellValue;
    public Vector2Int GridPosition => gridPosition;
    public bool IsDestructible => isDestructible;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public float HealthPercent => (float) currentHealth / maxHealth;
}