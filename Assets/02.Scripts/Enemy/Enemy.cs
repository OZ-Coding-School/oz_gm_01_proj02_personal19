using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A* 경로를 따라 이동하는 적 유닛
/// </summary>
public class Enemy : MonoBehaviour
{
    [Header("Movement Setting")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float waypointReachDistance = 0.2f;

    [Header("Path Setting")]
    [SerializeField] private bool recalculatePathOnBlock = true;
    [SerializeField] private float pathRecalculationeInterval = 1f;

    [Header("References")]
    [SerializeField] private Transform targetDestination;
    [SerializeField] private AStarPathfinding pathfinding;

    private List<Vector3> currentPath;
    private int currentWaypointIndex = 0;
    private float lastPathCalculationTime;

    private void Start()
    {
        if (pathfinding == null)
        {
            pathfinding = FindObjectOfType<AStarPathfinding>();
        }

        if(targetDestination == null)
        {
            GameObject target = GameObject.FindGameObjectWithTag("EnemyTarget");
            if(target != null)
            {
                targetDestination = target.transform;
            }
        }

        CalculatePath();
    }
    private void Update()
    {
        if(currentPath == null || currentPath.Count == 0)
        {
            if(Time.time - lastPathCalculationTime > pathRecalculationeInterval)
            {
                CalculatePath();
            }
            return;
        }

        MoveAlongPath();

        if(recalculatePathOnBlock && Time.time - lastPathCalculationTime > pathRecalculationeInterval)
        {
            RecalculatePath();
        }
    }
    /// <summary>
    /// 경로 계산
    /// </summary>
    private void CalculatePath()
    {
        if (targetDestination == null || pathfinding == null) return;

        currentPath = pathfinding.FindPath(transform.position, targetDestination.position);
        currentWaypointIndex = 0;
        lastPathCalculationTime = Time.time;

        if(currentPath == null || currentPath.Count == 0)
        {
            Debug.LogWarning($"Enemy {gameObject.name}: No Path found to target");
        }
    }
    /// <summary>
    /// 경로 재계산 (장애물 변경 감지)
    /// </summary>
    private void RecalculatePath()
    {
        Vector3 currentTarget = currentWaypointIndex < currentPath.Count ? currentPath[currentWaypointIndex] : targetDestination.position;

        List<Vector3> newPath = pathfinding.FindPath(transform.position, targetDestination.position);

        // 새 경로가 유효하고 현재 경로와 다르면 업데이트
        if (newPath != null || newPath.Count > 0)
        {
            currentPath = newPath;
            currentWaypointIndex = 0;
        }

        lastPathCalculationTime = Time.time;
    }
    /// <summary>
    /// 경로를 따라 이동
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

        if(moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime 
            );
        }

        //웨이 포인트 도달 확인
        float distanceToWayPoint = Vector3.Distance(transform.position, targetWaypoint);
        if(distanceToWayPoint < waypointReachDistance)
        {
            currentWaypointIndex++;
        }
    }
    /// <summary>
    /// 목적지 도달 시 호출
    /// </summary>
    private void OnReachDestination()
    {
        Debug.Log($"Enemy {gameObject.name} reached destination");

        //TODO: 게임로직 추가 (플레이어 체력 감소), 풀링 반환
        
    }
    /// <summary>
    /// 적이 죽었을 때 
    /// </summary>
    public void Die()
    {
        //TODO: 게임 로직 추가 및 풀링 반환
    }
    /// <summary>
    /// 디버그용 경로 시각화
    /// </summary>
    private void OnDrawGizmos()
    {
        if (currentPath == null || currentPath.Count == 0)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < currentPath.Count; i++)
        {
            Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
            Gizmos.DrawSphere(currentPath[i], 0.1f);
        }
    }
}
