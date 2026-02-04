using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;


public class TowerDragDropSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private TowerPoolManager towerPoolManager;
    [SerializeField] private ObstaclePoolManager obstaclePoolManager;
    [SerializeField] private AStarPathfinding pathfinding;

    [Header("Preview Settings")]
    [SerializeField] private Material validPlacementMaterial;
    [SerializeField] private Material invalidPlacementMaterial;
    [SerializeField] private GameObject rangeIndicatorPrefab;

    [Header("Rotation")]
    [SerializeField] private bool allowRotationDuringDrag = true;
    [SerializeField] private KeyCode rotateClockwiseKey = KeyCode.R;
    [SerializeField] private KeyCode rotateCounterClockwiseKey = KeyCode.E;

    [Header("State")]
    private TowerUIData currentDraggingTower;
    private GameObject placementPreview;
    private GameObject rangePreview;
    private TowerDirection currentDirection = TowerDirection.North;
    private Vector3 currentWorldPosition;
    private bool isValidPlacement =false;

    private void Start()
    {
        InitializeReferences();
    }
    private void Update()
    {
        if(currentDraggingTower != null && allowRotationDuringDrag)
        {
            if (Input.GetKeyDown(rotateClockwiseKey))
            {
                RotateClockwise();
            }
            else if (Input.GetKeyDown(rotateCounterClockwiseKey))
            {
                RotateCounterClockwise();
            }
        }
    }

    /// <summary>
    /// 참조 초기화
    /// </summary>
    private void InitializeReferences()
    {
        if(mainCamera != null)
            mainCamera = Camera.main;
        
        if(gridMap == null)
            gridMap = FindObjectOfType<GridMap>();

        if(towerPoolManager == null)
            towerPoolManager = FindObjectOfType<TowerPoolManager>();

        if(obstaclePoolManager == null)
            obstaclePoolManager = FindObjectOfType<ObstaclePoolManager>();

        if (pathfinding == null)
            pathfinding = FindObjectOfType<AStarPathfinding>();
    }

    /// <summary>
    /// 드래그 시작
    /// </summary>
    public void OnDragStart(TowerUIData towerUIData)
    {
        currentDraggingTower = towerUIData;
        currentDirection = TowerDirection.North;

        CreatePlacementPreview();

        Debug.Log($"Started dragging: {towerUIData.displayName}");
    }

    /// <summary>
    /// 드래그 업데이트
    /// </summary>
    public void OnDragUpdate(Vector2 screenPosition)
    {
        if(currentDraggingTower == null || placementPreview == null) return;

        //화면 위치를 월드 위치로 변환
        UpdatePlacementPosition(screenPosition);
    }

    /// <summary>
    /// 드래그 종료
    /// </summary>
    public void OnDrageEnd(Vector2 screenPosition)
    {
        if(currentDraggingTower == null) return;

        // 유효화 위치면 타워 배치
        if(isValidPlacement)
        {
            PlaceTower();
        }

        // 정리
        CleanupPreview();
        currentDraggingTower = null;
    }

    /// <summary>
    /// 배치 미리보기 생성
    /// </summary>
    private void CreatePlacementPreview()
    {
        if(currentDraggingTower == null || currentDraggingTower.towerData.prefab == null) return;

        // 미리보기 오브젝트 생성
        placementPreview = Instantiate(currentDraggingTower.towerData.prefab);

        // 충돌 비활성화
        Collider[] colliders = placementPreview.GetComponentsInChildren<Collider>();
        foreach(Collider col in colliders)
        {
            col.enabled = false;
        }

        //컴포넌트 비활성화 (동작 방지)
        MonoBehaviour[] scripts = placementPreview.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            script.enabled = false;
        }

        //초기 위치 (화면 밖)
        placementPreview.transform.position = new Vector3 (0, -100, 0);

        //범위 표시기 생성
        if(rangeIndicatorPrefab != null)
        {
            rangePreview =Instantiate(rangeIndicatorPrefab, placementPreview.transform);
            UpdateRangeIndicator();
        }
    }

    /// <summary>
    /// 배치 위치 업데이트
    /// </summary>
    private void UpdatePlacementPosition(Vector2 screenPosition)
    {
        //UI 영역 체크 (UI 위에서는 배치 안 함)
        if(IsPointerOverUI(screenPosition))
        {
            if(placementPreview != null)
            {
                placementPreview.SetActive(false);
            }
            return;
        }

        if(placementPreview != null)
        {
            placementPreview.SetActive(true);
        }

        //레이캐스트로 월드 위치 찾기
        Ray ray = mainCamera.ScreenPointToRay (screenPosition);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, 1000f, groundLayer))
        {
            //그리드에 스냅
            PathNode node = gridMap.GetNode(hit.point);

            if (node != null)
            {
                currentWorldPosition = node.worldPosition;
                placementPreview.transform.position = currentWorldPosition;
                placementPreview.transform.rotation = TowerRotationUtility.DirectionToQuaternion(currentDirection);

                // 배치 가능 여부 확인
                isValidPlacement = CanPlaceAt(node);

                // 재질 업데이트
                UpdatePreviewMaterial(isValidPlacement);

                // 범위 표시기 업데이트
                UpdateRangeIndicator();
            }
        }
    }

    /// <summary>
    /// UI 위에 포인터가 있는지 확인
    /// </summary>
    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = screenPosition;

        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        return results.Count > 0;
    }

    /// <summary>
    /// 배치 가능 여부 확인
    /// </summary>
    private bool CanPlaceAt(PathNode node)
    {
        if (node == null) return false;

        // 이미 타워나 장애물이 있는지 확인
        Tower existingTower = towerPoolManager.GetTowerAt(node.gridPosition);
        Obstacle existingObstacle = obstaclePoolManager.GetObstacleAt(node.gridPosition);

        if (existingTower != null || existingObstacle != null)
        {
            return false;
        }

        // 포인트 확인
        if(GameManager.Instance != null)
        {
            if (!GameManager.Instance.HasPoint(currentDraggingTower.towerData.buildCost))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 타워 배치
    /// </summary>
    private void PlaceTower()
    {
        if (currentDraggingTower == null || !isValidPlacement) return;

        if(GameManager.Instance != null)
        {
            if (!GameManager.Instance.SpendPoint(currentDraggingTower.towerData.buildCost))
            {
                Debug.LogWarning("Not enough point!");
                return;
            }
        }

        PathNode node = gridMap.GetNode(currentWorldPosition);
        if(node == null) return;

        Tower tower = towerPoolManager.SpawnTower(
            currentDraggingTower.towerData.towerName,
            currentWorldPosition,
            currentDirection,
            node.gridPosition,
            gridMap
            );

        if(tower != null)
        {
            Debug.Log($"Tower placed: {currentDraggingTower.displayName} at {node.gridPosition}");

            //TODO: 배치 사운드 
            //AudioManager.PlaySound("TowerPlaced")
        }
    }

    /// <summary>
    /// 미리보기 재질 업데이트
    /// </summary>
    private void UpdatePreviewMaterial(bool valid)
    {
        if(placementPreview == null) return;

        Material material = valid ? validPlacementMaterial : invalidPlacementMaterial;

        if (material != null)
        {
            Renderer[] renderers = placementPreview.GetComponentsInChildren<Renderer>();
            foreach(Renderer renderer in renderers)
            {
                renderer.material = material;
            }
        }
    }
    /// <summary>
    /// 범위 표시기 업데이트
    /// </summary>
    private void UpdateRangeIndicator()
    {
        if(rangePreview == null || currentDraggingTower == null) return;

        // 범위 크기 설정
        float rangeSize = Mathf.Max(
            currentDraggingTower.towerData.rangeWidth,
            currentDraggingTower.towerData.rangeHeight
            );

        rangePreview.transform.localScale = Vector3.one * rangeSize;

        // 색상 설정
        Renderer renderer = rangePreview.GetComponent<Renderer>();
        if( renderer != null )
        {
            renderer.material.color = isValidPlacement
                ? new Color(0, 1, 0, 0.3f)
                : new Color(1, 0, 0, 0.3f);
        }
    }

    /// <summary>
    /// 시계방향 회전
    /// </summary>
    private void RotateClockwise()
    {
        currentDirection = TowerRotationUtility.RotateClockwise(currentDirection);

        if(placementPreview != null)
        {
            placementPreview.transform.rotation = TowerRotationUtility.DirectionToQuaternion(currentDirection);
        }

        UpdateRangeIndicator();
    }

    /// <summary>
    /// 반시계방향 회전
    /// </summary>
    private void RotateCounterClockwise()
    {
        currentDirection = TowerRotationUtility.RotateCounterClockwise(currentDirection);

        if (placementPreview != null)
        {
            placementPreview.transform.rotation = TowerRotationUtility.DirectionToQuaternion(currentDirection);
        }

        UpdateRangeIndicator();
    }

    /// <summary>
    /// 미리보기 정리
    /// </summary>
    private void CleanupPreview()
    {
        if(placementPreview != null)
        {
            Destroy(placementPreview);
            placementPreview = null;
        }
        
        if(rangePreview != null)
        {
            Destroy(rangePreview); 
            rangePreview = null;
        }

        currentDirection = TowerDirection.North;
        isValidPlacement = false;
    }

    private void ShowTooltip()
    {

    }

    public bool IsDragging => currentDraggingTower != null;
    public TowerUIData CurrentDraggingTower => currentDraggingTower;
}
