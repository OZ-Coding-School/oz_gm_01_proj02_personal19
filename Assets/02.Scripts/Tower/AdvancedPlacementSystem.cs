using System;
using UnityEngine;

public enum PlacementMode
{
    None,
    Tower,
    Obstacle
}
public class AdvancedPlacementSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private TowerPoolManager towerPoolManager;
    [SerializeField] private ObstaclePoolManager obstaclePoolManager;
    [SerializeField] private AStarPathfinding pathfinding;

    [Header("Placement Settings")]
    [SerializeField] private bool requirePathAfterPlacement = true;
    [SerializeField] private Material validPlacementMaterial;
    [SerializeField] private Material invalidPlacementMaterial;

    [Header("UI References")]
    [SerializeField] private GameObject rangePreviewPrefab;

    private PlacementMode currentMode = PlacementMode.None;
    private GameObject placementPreview;
    private GameObject rangePreview;
    private TowerDirection currentTowerDirection = TowerDirection.North;

    private string selectedTowerType;
    private string selectedObstacleType;

    private void Start()
    {
        if(mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (gridMap == null)
        {
            gridMap = FindObjectOfType<GridMap>();
        }

        if(towerPoolManager == null)
        {
            towerPoolManager = FindObjectOfType<TowerPoolManager>();
        }

        if(pathfinding == null)
        {
            pathfinding = FindObjectOfType<AStarPathfinding>();
        }
    }
    
    private void Update()
    {
        if (currentMode == PlacementMode.None) return;

        UpdatePlacementPreview();

        if(Input.GetMouseButtonDown(0))
        {
            TryPlace();
        }

        if(currentMode == PlacementMode.Tower)
        {
            if(Input.GetKeyDown(KeyCode.R))
            {
                RotateTower(true);
            }
            else if(Input.GetKeyDown(KeyCode.E))
            {
                RotateTower(false);
            }
        }

        if(Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
        {
            CancelPlacement();
        }
    }

    /// <summary>
    /// 타워 배치 모드 시작
    /// </summary>
    public void StartPlacingTower(string towerType)
    {
        CancelPlacement();

        currentMode = PlacementMode.Tower;
        selectedTowerType = towerType;

        //타워 풀에서 미리보기용 데이터 가져오기
        CreateObstaclePreview(towerType);
    }

    /// <summary>
    /// 장애물 배치 모드 시작
    /// </summary>
    public void StartPlacingObstacle(string obstacleType)
    {
        CancelPlacement();

        currentMode = PlacementMode.Obstacle;
        selectedObstacleType = obstacleType;

        CreateObstaclePreview(obstacleType);
    }
    /// <summary>
    /// 타워 미리보기 생성
    /// </summary>
    private void CreateTowerPreview(string towerType)
    {
        TowerData towerData = GetTowerData(towerType);

        // 임시로 풀에서 가져와서 미리보기로 사용
        // TODO: 실제로는 별도의 미리보기 프리팹을 사용하는 것이 좋음
        if (towerData != null && towerData.prefab != null)
        {
            placementPreview = Instantiate(towerData.prefab);

            //미리보기 설정
            SetupPreview(placementPreview);
        }
    }
    /// <summary>
    /// 장애물 미리보기 생성
    /// </summary>
    private void CreateObstaclePreview(string obstacleType)
    {
        GameObject obstaclePrefab = GetObstanclePrefab(obstacleType);

        if(obstaclePrefab != null)
        {
            placementPreview = Instantiate(obstaclePrefab);
            SetupPreview(placementPreview);
        }

    }
    /// <summary>
    /// 미리보기 오브젝트 설정
    /// </summary>
    private void SetupPreview(GameObject preview)
    {
        Collider[] colliders =preview.GetComponentsInChildren<Collider>();
        foreach(Collider collider in colliders)
        {
            collider.enabled = false;
        }

        // 반투명 재질 적용
        SetPreviewMaterial(validPlacementMaterial);
    }
    /// <summary>
    /// 배치 미리보기 업데이트
    /// </summary>
    private void UpdatePlacementPreview()
    {
        if (placementPreview == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            //그리드에 스냅
            PathNode node = gridMap.GetNode(hit.point);
            if (node != null)
            {
                placementPreview.transform.position = node.worldPosition;
                placementPreview.transform.rotation = GetCurrentRotation();

                //배치 가능 여부에 따라 색상 변경
                bool canPlace = CanPlaceAt(node);
                SetPreviewMaterial(canPlace ? validPlacementMaterial : invalidPlacementMaterial);

                //타워 범위 표시
                if (currentMode == PlacementMode.Tower)
                {
                    UpdateTowerRangePreview(node.gridPosition);
                }
            }
        }
    }

    /// <summary>
    /// 타워 범위 미리보기 업데이트
    /// </summary>
    private void UpdateTowerRangePreview(Vector2Int gridPos)
    {
        TowerData towerData = GetTowerData(selectedTowerType);
        if(towerData == null) return;

        Vector2Int[] rangeTiles = TowerRotationUtility.GetRangeTiles(
            gridPos,
            towerData.rangeWidth,
            towerData.rangeHeight,
            currentTowerDirection
            );

        //범위 시각화
        //TODO: 개선된 시각화 로직으로 수정
    }
    private void TryPlace()
    {
        if (placementPreview == null) return;

        Vector3 position = placementPreview.transform.position;
        PathNode node = gridMap.GetNode(position);

        if(node != null && CanPlaceAt(node))
        {
            if(currentMode == PlacementMode.Tower)
            {
                PlaceTower(node);
            }
            else if(currentMode == PlacementMode.Obstacle)
            {
                PlaceObstacle(node);
            }
        }
    }

    /// <summary>
    /// 타워 배치
    /// </summary>
    private void PlaceTower(PathNode node)
    {
        Tower tower = towerPoolManager.SpawnTower(
            selectedTowerType,
            node.worldPosition,
            currentTowerDirection,
            node.gridPosition,
            gridMap
            );

        if (tower != null)
        {
            Debug.Log($"Tower placed: {selectedTowerType} at {node.gridPosition} facing {currentTowerDirection}"); 
            //계속 배치 모드 유지
            //CancelPlacement();
        }
    }

    /// <summary>
    /// 장애물 배치
    /// </summary>
    private void PlaceObstacle(PathNode node)
    {
        Obstacle obstacle = obstaclePoolManager.SpawnObstacle(
            selectedObstacleType,
            node.worldPosition,
            node.gridPosition,
            gridMap
            );

        if(obstacle != null)
        {
            Debug.Log($"Obstacle placed: {selectedObstacleType} at {node.gridPosition}");

            // 그리드 업데이트 (장애물은 길을 막음)
            gridMap.SetWalkable(node.worldPosition, false);

            // 모든 적의 경로 재계산
            RecalculateAllEnemyPaths();

            //계속 배치 모드 유지
            //CancelPlacement();
        }
    }

    /// <summary>
    /// 해당 위치에 배치 가능한지 확인
    /// </summary>
    private bool CanPlaceAt(PathNode node)
    {
        if(node == null) return false;

        //타워 배치
        if (currentMode == PlacementMode.Tower)
        {
            //타워는 이미 타워나 장애물이 있는 곳에 배치 불가
            Tower existingTower = towerPoolManager.GetTowerAt(node.gridPosition);
            Obstacle existingObstacle = obstaclePoolManager.GetObstacleAt(node.gridPosition);

            return existingTower == null && existingObstacle == null;
        }
        //장애물 배치
        else if(currentMode == PlacementMode.Obstacle)
        {
            //이미 무언가 있는지 확인
            if(!node.isWalkable) return false;

            Tower existingTower = towerPoolManager.GetTowerAt(node.gridPosition);
            Obstacle existingObstacle = obstaclePoolManager.GetObstacleAt(node.gridPosition);

            if (existingTower != null && existingObstacle != null) return false;

            //경로 차단 여부 확인
            if(requirePathAfterPlacement)
            {
                return CheckPathExistsAfterPlacement(node);
            }
            return true;
        }
        return false;
    }
    private bool CheckPathExistsAfterPlacement(PathNode node)
    {
        bool originalWalkable = node.isWalkable;
        node.isWalkable = false;

        GameObject enemyTarget = GameObject.FindGameObjectWithTag("EnemyTarget");
        GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");

        bool pathExists = true;

        if (enemyTarget != null && spawnPoint != null && pathfinding != null)
        {
            var path = pathfinding.FindPath(spawnPoint.transform.position, enemyTarget.transform.position);
            pathExists = (path != null && path.Count > 0);
        }

        node.isWalkable = originalWalkable;

        return pathExists;
    }

    /// <summary>
    /// 타워 회전
    /// </summary>
    private void RotateTower(bool clockwise)
    {
        if(clockwise)
        {
            currentTowerDirection = TowerRotationUtility.RotateClockwise(currentTowerDirection);
        }
        else
        {
            currentTowerDirection = TowerRotationUtility.RotateCounterClockwise(currentTowerDirection);
        }

        if(placementPreview != null)
        {
            placementPreview.transform.rotation = GetCurrentRotation();
        }
    }
    private Quaternion GetCurrentRotation()
    {
        if(currentMode == PlacementMode.Tower)
        {
            return TowerRotationUtility.DirectionToQuaternion(currentTowerDirection);
        }
        return Quaternion.identity;
    }
    /// <summary>
    /// 배치 취소
    /// </summary>
    public void CancelPlacement()
    {
        currentMode = PlacementMode.None;

        if(currentMode == PlacementMode.Tower)
        {
            Destroy(placementPreview);
            placementPreview = null;
        }

        if(rangePreview != null)
        {
            Destroy(rangePreview);
            rangePreview = null;
        }
    }

    public void RemoveAt(Vector2Int gridPosition)
    {
        Tower tower = towerPoolManager.GetTowerAt(gridPosition);
        if(tower != null)
        {
            towerPoolManager.ReturnTower(tower);
            Debug.Log($"Tower removed from {gridPosition}");
            return;
        }

        // 장애물 확인
        Obstacle obstacle = obstaclePoolManager.GetObstacleAt(gridPosition);
        if(obstacle != null)
        {
            obstaclePoolManager.ReturnObstacle(obstacle);
            Debug.Log($"Obstacle removed from {gridPosition}");
        }
    }
    private void RecalculateAllEnemyPaths()
    {
        EnemyAdvanced[] enemies = FindObjectsOfType<EnemyAdvanced>();
        foreach(EnemyAdvanced enemy in enemies)
        {
            enemy.SendMessage("CalculatePath", SendMessageOptions.DontRequireReceiver);
        }
    }
    private void SetPreviewMaterial(Material material)
    {
        if (placementPreview == null || material == null) return;
        Renderer[] renderers = placementPreview.GetComponentsInChildren<Renderer>();
        foreach(Renderer renderer in renderers)
        {
            renderer.material = material;
        }
    }
    private TowerData GetTowerData(string towerType)
    {
        // TODO: TowerPoolManager에서 데이터 가져오는 로직 필요
        return null;
    }
    private GameObject GetObstanclePrefab(string obstancleType)
    {
        // TODO: ObstaclePoolManager에서 프리팹 가져오기
        return null;
    }

    public PlacementMode CurrentMode => currentMode;
    public TowerDirection CurrentDiretion => currentTowerDirection;
}