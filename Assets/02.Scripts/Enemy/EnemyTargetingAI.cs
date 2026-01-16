using UnityEngine;
using System.Collections.Generic;

public enum TargetPriority
{
    Nearest,
    Farthest,
    Strongest,
    Weekest,
    Flying,
    NewestTower
}

public class EnemyTargetingAI : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Target Priority")]
    [SerializeField] private TargetPriority targetPriority = TargetPriority.NewestTower;

    [Header("References")]
    private EnemyAdvanced enemyScript;
    private Tower currentTargetTower;
    private float lastAttackTime;
    private List<Tower> towersInRange = new List<Tower>();

    private void Awake()
    {
        enemyScript = GetComponent<EnemyAdvanced>();
    }
    private void Update()
    {
        // 범위 내 타워 업데이트
        UpdateTowersInRange();

        // 타겟 선택
        SelectTarget();
        
        //타워 공격

        //타워가 없으면 계속 이동
        if(currentTargetTower == null)
        {
            // 정상 이동 
        }
        else
        {
            // 타워 공격 중이면 이동 멈춤
            //enemyScript.StopMovement();
        }
    }

    /// <summary>
    /// 범위 내 타워 목록 업데이트
    /// </summary>
    private void UpdateTowersInRange()
    {
        towersInRange.Clear();

        TowerPoolManager towerManager = FindAnyObjectByType<TowerPoolManager>();
        if (towerManager == null) return;

        List<Tower> allTowers = towerManager.ActiveTowers;

        foreach (Tower tower in allTowers)
        {
            if (tower == null || !tower.gameObject.activeSelf) continue;

            float distance = Vector3.Distance(transform.position, tower.transform.position);

            if (distance <= attackRange)
            {
                towersInRange.Add(tower);
            }
        }

        // 현재 타겟이 범위를 벗어났으면 해제
        if(currentTargetTower != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, currentTargetTower.transform.position);
            if(distanceToTarget > attackRange)
            {
                currentTargetTower = null;
            }
        }
    }
    private void SelectTarget()
    {
        if(towersInRange.Count == 0)
        {
            currentTargetTower = null;
            return;
        }

        switch(targetPriority)
        {
            case TargetPriority.NewestTower:
                currentTargetTower = GetNewestTower();
                break;

            case TargetPriority.Nearest:
                currentTargetTower = GetNearestTower();
                break;

            case TargetPriority.Farthest:
                currentTargetTower = GetFarthestTower();
                break;

            default:
                currentTargetTower = towersInRange[0]; 
                break;
        }
    }
    /// <summary>
    /// 가장 최근에 설치된 타워 찾기
    /// </summary>
    private Tower GetNewestTower()
    {
        // 타워에 설치 시간 정보가 필요
        Tower newestTower = null;
        float latestTime = float.MinValue;

        foreach(Tower tower in towersInRange)
        {
            float placementTime = tower.GetPlacementTime();
            if(placementTime > latestTime)
            {
                latestTime = placementTime;
                newestTower = tower;
            }
        }

        return newestTower;
    }

    /// <summary>
    /// 가장 가까운 타워 찾기
    /// </summary>
    private Tower GetNearestTower()
    {
        Tower nearest = null;
        float minDistance = float.MaxValue;

        foreach(Tower tower in towersInRange)
        {
            float distance = Vector3.Distance(transform.position, tower.transform.position);
            if(distance < minDistance)
            {
                minDistance= distance;
                nearest = tower;
            }
        }
        return nearest;
    }

    /// <summary>
    /// 가장 먼 타워 찾기
    /// </summary>
    private Tower GetFarthestTower()
    {
        Tower farthest = null;
        float maxDistance = float.MinValue;

        foreach(Tower tower in towersInRange)
        {
            float distance = Vector3.Distance(transform.position, tower.transform.position);
            if(distance > maxDistance)
            {
                maxDistance = distance;
                farthest = tower;
            }
        }

        return farthest;
    }
    
    /// <summary>
    /// 타워 공격
    /// </summary>
    private void AttackTower()
    {
        if (currentTargetTower == null) return;

        TowerHealth towerHealth = currentTargetTower.GetComponent<TowerHealth>();
        if(towerHealth != null)
        {
            towerHealth.TakeDamage(attackDamage);
            Debug.Log($"Enemy attacked tower for {attackDamage} damage");
        }
    }
    
    /// <summary>
    /// 타겟 우선순위 변경
    /// </summary>
    public void SetTargetPriority(TargetPriority priority)
    {
        targetPriority = priority;
    }

    // Getter
    public Tower CurrentTarget => currentTargetTower;
    public int TowersInRangeCount => towersInRange.Count;

    // 디버그 시각화
    private void OnDrawGizmosSelected()
    {
        // 공격 범위 표시
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // 현재 타겟 표시
        if(currentTargetTower != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, currentTargetTower.transform.position);
        }
    }
}