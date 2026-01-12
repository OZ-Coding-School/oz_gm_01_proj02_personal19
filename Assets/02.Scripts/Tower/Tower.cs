using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using UnityEditor.Animations;

public class Tower : MonoBehaviour, IPoolable
{
    [Header("Tower Settings")]
    [SerializeField] private TowerData towerData;
    [SerializeField] private TowerDirection currentDirection = TowerDirection.North;

    [Header("Visual")]
    [SerializeField] private Transform turretTransform;
    [SerializeField] private GameObject rangeIndicator;
    [SerializeField] private LineRenderer attackLineRenderer;

    [Header("Effects")]
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private GameObject hitEffectPrefab;

    private List<EnemyAdvanced> currentTargets = new();
    private Vector2Int gridPosition;
    private GridMap gridMap;
    private float nextAttackTime;
    private bool isActive;
    private float placementTime;  //설치 시간

    public bool IsActive => isActive;
    public GameObject GameObject => gameObject;

    void Update()
    {
        if (!isActive) return;

        UpdateTargets();

        if(Time.time >= nextAttackTime && currentTargets.Count > 0 )
        {
            Attack();
            nextAttackTime = Time.time + (1f/ towerData.attackSpeed);
        }

        if(turretTransform != null && currentTargets.Count > 0)
        {
            RotateTurrentToTarget(currentTargets[0]);
        }
    }

    /// <summary>
    /// 타워 초기화
    /// </summary>
    public void Initialize(TowerData data, Vector2Int gridPos, TowerDirection direction, GridMap map)
    {
        towerData = data;
        gridPosition = gridPos;
        currentDirection = direction;
        gridMap = map;
        placementTime = Time.time;

        SetDirection(direction);

        UpdateRangeIndicator();
    }
    
    /// <summary>
    /// 타워 방향 설정
    /// </summary>
    public void SetDirection(TowerDirection direction)
    {
        currentDirection = direction;
        transform.rotation = TowerRotationUtility.DirectionToQuaternion(direction);
        UpdateRangeIndicator();
    }

    ///// <summary>
    ///// 타워 회전(시계방향)
    ///// </summary>
    //public void RotateClockwise()
    //{
    //    currentDirection = TowerRotationUtility.RotateClockwise(currentDirection);
    //    transform.rotation = TowerRotationUtility.DirectionToQuaternion(currentDirection);
    //    UpdateRangeIndicator();
    //}
    ///// <summary>
    ///// 타워 회전 (반시계방향)
    ///// </summary>
    //public void RotateCounterClockwise()
    //{
    //    currentDirection = TowerRotationUtility.RotateCounterClockwise(currentDirection);
    //    transform.rotation = TowerRotationUtility.DirectionToQuaternion(currentDirection);
    //    UpdateRangeIndicator();
    //}

    /// <summary>
    /// 범위 내 타겟 업데이트 - 공중 유닛 우선
    /// </summary>
    public void UpdateTargets()
    {
        // 죽은 타겟 제거
        currentTargets.RemoveAll(enemy => enemy == null || !enemy.gameObject.activeSelf);

        // 범위를 벗어난 타겟 제거
        currentTargets.RemoveAll(enemy => !IsInRange(enemy.transform.position));

        //최대 타겟 수 확인
        if (currentTargets.Count >= towerData.maxTargets) return;

        // 새로운 타겟 찾기
        EnemyAdvanced[] allEnemies = FindObjectsOfType<EnemyAdvanced>();

        //범위 내 적들을 공중/ 지상으로 분류
        List<EnemyAdvanced> flyingEnemies = new List<EnemyAdvanced>();
        List<EnemyAdvanced> groundEnemies = new List<EnemyAdvanced>();

        foreach(EnemyAdvanced enemy in allEnemies)
        {
            if (currentTargets.Contains(enemy)) continue;
            if(!IsInRange(enemy.transform.position)) continue;

            //공중 유닛 우선
            if(enemy.GetMovementType() == MovementType.Flying)
            {
                flyingEnemies.Add(enemy);
            }
            else
            {
                groundEnemies.Add(enemy);
            }
        }

        // 공중 유닛부터 타겟 추가
        foreach(EnemyAdvanced enemy in flyingEnemies)
        {
            if (currentTargets.Count >= towerData.maxTargets) break;
            currentTargets.Add(enemy);
        }

        //공중 유닛이 부족하면 지상 유닛 추가
        foreach(EnemyAdvanced enemy in groundEnemies)
        {
            if (currentTargets.Count >= towerData.maxTargets) break;
            currentTargets.Add(enemy);
        }
    }

    /// <summary>
    /// 특정 위치가 공격 범위 내에 있는지 확인
    /// </summary>
    private bool IsInRange(Vector3 worldPosition)
    {
        if (gridMap == null) return false;

        Vector2Int targetTile = gridMap.GetGridPosition(worldPosition);
        Vector2Int[] rangeTiles = TowerRotationUtility.GetRangeTiles(
            gridPosition,
            towerData.rangeWidth,
            towerData.rangeHeight,
            currentDirection
            );

        return rangeTiles.Contains(targetTile);
    }

    /// <summary>
    /// 공격 실행
    /// </summary>
    private void Attack()
    {
        foreach(EnemyAdvanced enemy in currentTargets)
        {
            if(enemy == null || !enemy.gameObject.activeSelf) continue;

            // 데미지 적용
            ApplyDamage(enemy);

            // 공격 이펙트
            ShowAttackEffect(enemy.transform.position);
        }
    }

    /// <summary>
    /// 데미지 적용
    /// </summary>
    private void ApplyDamage(EnemyAdvanced enemy)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.TakeDamage(towerData.damamge);
        }
        else
        {
            enemy.Die();
        }
    }
    /// <summary>
    /// 포탑을 타겟 방향으로 회전
    /// </summary>
    private void RotateTurrentToTarget(EnemyAdvanced target)
    {
        if(target == null) return;

        Vector3 direction = target.transform.position - turretTransform.position;
        direction.y = 0;

        if(direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            turretTransform.rotation = Quaternion.Slerp(
                turretTransform.rotation,
                targetRotation,
                Time.deltaTime * 5f
                );
        }
    }

    /// <summary>
    /// 공격 라인 표시
    /// </summary>
    private System.Collections.IEnumerator ShowAttackLine(Vector3 targetPosition)
    {
        attackLineRenderer.enabled = true;
        attackLineRenderer.SetPosition(0, turretTransform.position);
        attackLineRenderer.SetPosition(1, targetPosition);

        yield return new WaitForSeconds(0.1f);

        attackLineRenderer.enabled = false;
    }

    /// <summary>
    /// 공격 라인 표시
    /// </summary>
    private void ShowAttackEffect(Vector3 targetPostion)
    {
        if (muzzleFlashPrefab != null && turretTransform != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, turretTransform.position, Quaternion.identity);
            Destroy(flash, 0.2f);
        }
    }
    /// <summary>
    /// 범위 표시기 업데이트
    /// </summary>
    private void UpdateRangeIndicator()
    {
        if (rangeIndicator == null || gridMap == null) return;
        Vector2Int[] rangeTiles = TowerRotationUtility.GetRangeTiles(
            gridPosition,
            towerData.rangeWidth,
            towerData.rangeHeight,
            currentDirection
            );

        // 범위 표시(간단한 시각화)
    }
    /// <summary>
    /// 범위 표시기 on/off
    /// </summary>
    public void ShowRange(bool show)
    {
        if(rangeIndicator != null)
        {
            rangeIndicator.SetActive(show);
        }
    }
    /// <summary>
    /// 현재 타겟 수 가져오기
    /// </summary>
    public int GetCurrnetTargetCount()
    {
        return currentTargets.Count;
    }

    /// <summary>
    /// 타워가 최대 타겟 수에 도달했는지
    /// </summary>
    public bool IsAtMaxCapacity()
    {
        return currentTargets.Count >= towerData.maxTargets;
    }
    public void OnSpawn()
    {
        isActive = true;
        currentTargets.Clear();
        nextAttackTime = 0;
    }
    public void OnDespawn()
    {
        isActive = false;
        currentTargets.Clear();

        if(rangeIndicator != null)
        {
            rangeIndicator.SetActive(false);
        }
    }
    public TowerData Data => towerData;
    public TowerDirection Direction => currentDirection;
    public Vector2Int GridPostion => GridPostion;
    public float GetPlacementTime() => placementTime; // 설치시간 반환

    // 디버그용 Gizmos
    private void OnDrawGizmosSelected()
    {
        if(gridMap == null || towerData == null) return;

        Vector2Int[] rangTiles = TowerRotationUtility.GetRangeTiles(
            gridPosition,
            towerData.rangeWidth,
            towerData.rangeHeight,
            currentDirection
            );

        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        foreach(Vector2Int tile in rangTiles)
        {
            Vector3 worldPos = gridMap.GetWorldPosition(tile.x, tile.y);
            Gizmos.DrawCube(worldPos, Vector3.one * 0.9f);
        }

        //현재타겟 표시
        Gizmos.color = Color.yellow;
        foreach(EnemyAdvanced target in currentTargets)
        {
            if(target != null)
            {
                Gizmos.DrawLine(transform.position, target.transform.position);
                Gizmos.DrawWireSphere(target.transform.position, 0.5f);
            }
        }
    }
}