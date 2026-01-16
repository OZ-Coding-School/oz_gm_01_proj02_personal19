using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 이동 타입 정의
/// </summary>
public enum MovementType
{
    Ground,       //지상 유닛 (A* 경로 사용)
    Flying,       //공중 유닛 (직선 이동, 지형 무시)
    Teleporting   //순간이동 유닛 (A* + 순간이동)
}

/// <summary>
/// A* 경로를 따라 이동하는 적 유닛 (순간이동 및 비행기능 추가)
/// </summary>
public class EnemyAdvanced : MonoBehaviour
{
    [Header("Movement Type")]
    [SerializeField] private MovementType movementType;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float waypointReachDistance = 0.2f;

    [Header("Flying Settings")]
    [SerializeField] private float flyingHeight = 2f;
    [SerializeField] private bool smoothHeightTransition = true;

    [Header("Path Settings")]
    [SerializeField] private bool recalculatePathOnBlock = true;
    [SerializeField] private float pathRecalculationInterval = 1f;

    [Header("Teleport Settings")]
    [SerializeField] private List<TeleportPoint> teleportPoints = new();
    [SerializeField] private float teleportCooldown = 0.5f;
    [SerializeField] private GameObject teleportEffectPrefab;

    [Header("References")]
    [SerializeField] private Transform targetDestination;
    [SerializeField] private AStarPathfinding pathfinding;
    [SerializeField] private EnemyStats enemyStats;

    private List<Vector3> currentPath;
    private int currentWaypointIndex = 0;
    private float lastPathCalculationTime;
    private float lastTeleportTime;
    private bool isTeleporting = false;

    private void Start()
    {
        if (pathfinding == null)
        {
            pathfinding = FindObjectOfType<AStarPathfinding>();
        }

        if (targetDestination == null)
        {
            GameObject target = GameObject.FindGameObjectWithTag("EnemyTarget");
            if (target != null)
            {
                targetDestination = target.transform;
            }
        }

        if(movementType == MovementType.Teleporting && teleportPoints.Count == 0)
        {
            TeleportPointManager manager = FindFirstObjectByType<TeleportPointManager>();
            if(manager != null)
            {
                teleportPoints = manager.GetTeleportPoints();
            }
        }

        CalculatePath();

        // 비행유닛이면 높이 조정
        if (movementType == MovementType.Flying)
        {
            Vector3 pos = transform.position;
            pos.y = flyingHeight;
            transform.position = pos;
        }
    }
    private void Update()
    {
        if (isTeleporting) return;

        if(movementType == MovementType.Teleporting)
        {
            CheckTeleportPoints();
        }

        if(currentPath == null || currentPath.Count == 0)
        {
            if (Time.time - lastPathCalculationTime > teleportCooldown)
            {
                CalculatePath();
            }
            return;
        }

        switch(movementType)
        {
            case MovementType.Ground:
                MoveAlongPath();
                break;
            case MovementType.Flying:
                MoveDirectlyFlying();
                break;
            case MovementType.Teleporting:
                MoveAlongPath();
                break;
        }

        if(movementType == MovementType.Ground && recalculatePathOnBlock && 
            Time.time - lastPathCalculationTime > pathRecalculationInterval)
        {
            RecalculatePath();
        }
    }
    /// <summary>
    /// 순간이동 포인트 체크
    /// </summary>
    private void CheckTeleportPoints()
    {
        if (Time.time - lastTeleportTime < teleportCooldown) return;

        foreach(TeleportPoint teleport in teleportPoints)
        {
            if(teleport.IsInEntranceRange(transform.position))
            {
                PerformTeleport(teleport);
                break;
            }
        }
    }
    /// <summary>
    /// 순간이동 실행
    /// </summary>
    private void PerformTeleport(TeleportPoint teleport)
    {
        if (teleport.exit == null) return;

        isTeleporting = true;

        //입구 이펙트
        if(teleportEffectPrefab != null )
        {
            Instantiate(teleportEffectPrefab, transform.position, Quaternion.identity);
        }

        //순간이동
        transform.position = teleport.exit.position;

        //출구 이펙트
        if(teleportEffectPrefab != null )
        {
            Instantiate(teleportEffectPrefab, transform.position, Quaternion.identity);
        }
        
        //경로 재계산
        CalculatePath();

        //잠시 후 이동 재개
        Invoke(nameof(ResumMovement), 0.2f);

        Debug.Log($"Enemy {gameObject.name} teleported from {teleport.entrance.position} to {teleport.exit.position}");
    }
    private void ResumMovement()
    {
        isTeleporting = false;
    }
    /// <summary>
    /// 비행 유닛의 직선 이동 (지형 무시)
    /// </summary>
    private void MoveDirectlyFlying()
    {
        if(targetDestination == null) return;

        Vector3 targetPos = targetDestination.position;
        targetPos.y = flyingHeight;

        Vector3 direction = (targetPos - transform.position).normalized;

        transform.position += direction * moveSpeed * Time.deltaTime;

        if(smoothHeightTransition)
        {
            Vector3 pos = transform.position;
            pos.y = Mathf.Lerp(pos.y, flyingHeight, Time.deltaTime * 5f);
            transform.position = pos;
        }
        else
        {
            Vector3 pos = transform.position;
            pos.y = flyingHeight;
            transform.position = pos;
        }

        //회전
        if(direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
                );
        }

        float distanceToTarget = Vector3.Distance(transform.position, targetPos);
        if (distanceToTarget < waypointReachDistance)
        {
            OnReachDestination();
        }
    }
    /// <summary>
    /// 경로 계산
    /// </summary>
    private void CalculatePath()
    {
        if(targetDestination == null || pathfinding == null) return;

        if(movementType == MovementType.Flying)
        {
            return;
        }

        currentPath = pathfinding.FindPath(transform.position, targetDestination.position);
        currentWaypointIndex = 0;
        lastPathCalculationTime = Time.time;

        if(currentPath == null || currentPath.Count == 0)
        {
            Debug.LogWarning($"Enemy {gameObject.name}: No path found to target!");
        }
    }
    /// <summary>
    /// 경로 재계산
    /// </summary>
    private void RecalculatePath()
    {
        Vector3 currentTarget = currentWaypointIndex < currentPath.Count ?
            currentPath[currentWaypointIndex] : targetDestination.position;

        List<Vector3> newPath = pathfinding.FindPath(transform.position, targetDestination.position);

        if (newPath != null && newPath.Count > 0)
        {
            currentPath = newPath;
            currentWaypointIndex = 0;
        }

        lastPathCalculationTime = Time.time;
    }
    /// <summary>
    /// 경로를 따라 이동 (지상 유닛)
    /// </summary>
    private void MoveAlongPath()
    {
        if(currentWaypointIndex >= currentPath.Count)
        {
            OnReachDestination();
            return;
        }

        Vector3 targetWaypoint = currentPath[currentWaypointIndex];
        Vector3 moveDirection = (targetWaypoint - transform.position).normalized;

        //이동
        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        //회전
        if(moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
                );
        }

        //웨이포인트 도달 확인
        float distanceToWaypoint = Vector3.Distance(transform.position, targetWaypoint);
        if(distanceToWaypoint < waypointReachDistance)
        {
            currentWaypointIndex++;
        }
    }
    /// <summary>
    /// 목적지 도달 시 호출
    /// </summary>
    private void OnReachDestination()
    {
        Debug.Log($"Enemy {gameObject.name} reached destination!");

        ApplyDefensePointDamage();

        Destroy(gameObject);
    }

    /// <summary>
    /// EnemyStats 설정
    /// </summary>
    public void SetEnemyStats(EnemyStats stats)
    {
        enemyStats = stats;
    }
    private void ApplyDefensePointDamage()
    {
        int damage = 1;

        if (enemyStats != null)
        {
            damage = enemyStats.defensePointDamage;
        }

        if(GameManager.Instance != null)
        {
            GameManager.Instance.DamagePlayer(damage);
        }

        Debug.Log($"Player took {damage} defense point damage!");
    }
    /// <summary>
    /// 적이 죽었을 때
    /// </summary>
    public void Die()
    {
        //Dequeue();
    }
    /// <summary>
    /// 외부에서 순간이동 포인트 추가
    /// </summary>
    public void AddTeleportPoint(TeleportPoint point)
    {
        if(!teleportPoints.Contains(point))
        {
            teleportPoints.Add(point);
        }
    }
    /// <summary>
    /// 이동 타입 변경 (런타임에 변경 가능)
    /// </summary>
    public void SetMovementType(MovementType type)
    {
        movementType = type;

        if(type == MovementType.Flying)
        {
            Vector3 pos = transform.position;
            pos.y = flyingHeight;
            transform.position = pos;
        }

        CalculatePath();
    }

    public MovementType GetMovementType() => movementType;

    //디보그용 경로 시각화
    private void OnDrawGizmos()
    {
        //경로 표시 (지상 유닛만)
        if (movementType == MovementType.Flying && currentPath != null && currentPath.Count > 0)
        {
            Gizmos.color = Color.green;

            for(int i = 0; i<currentPath.Count; i++)
            {
                Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
                Gizmos.DrawSphere(currentPath[i], 0.1f);
            }

            if(currentPath.Count > 0)
            {
                Gizmos.DrawSphere(currentPath[currentPath.Count - 1], 0.1f);
            }

            // 현재 목표 웨이포인트 강조
            if(currentWaypointIndex < currentPath.Count)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(currentPath[currentWaypointIndex], 0.2f);
            }
        }

        // 비행 유닛 직선 경로 표시
        if(movementType == MovementType.Flying && targetDestination != null)
        {
            Gizmos.color = Color.cyan;
            Vector3 targetPos = targetDestination.position;
            targetPos.y = flyingHeight;
            Gizmos.DrawLine(transform.position, targetPos);
        }

        // 순간이동 포인트 범위 표시
        if (movementType == MovementType.Teleporting)
        {
            Gizmos.color = Color.magenta;
            foreach (TeleportPoint tp in teleportPoints)
            {
                if (tp.entrance != null)
                {
                    Gizmos.DrawWireSphere(tp.entrance.position, tp.activationRadius);
                }
            }
        }
    }
}
