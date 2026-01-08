using UnityEngine;

public class Towerplacement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;

    [Header("Tower Settings")]
    [SerializeField] private GameObject towerPrefab;
    [SerializeField] private Material validPlaceMentMaterial;
    [SerializeField] private Material invalidPlacementMaterial;

    private GameObject placementPreview;
    private bool isPlacingTower = false;

    private void Start()
    {
        if(mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if(gridMap == null)
        {
            gridMap = FindObjectOfType<GridMap>();
        }
    }
    private void Update()
    {
        if(isPlacingTower)
        {
            UpdatePlacementPreview();

            if(Input.GetMouseButtonDown(0))
            {
                TryPlaceTower();
            }

            if(Input.GetKeyDown(KeyCode.Escape))
            {
                CancelPlacement();
            }
        }
    }
    /// <summary>
    /// 타워 배치 모드 시작
    /// </summary>
    public void StartPlacingTower(GameObject tower)
    {
        if (tower == null)
            return;

        towerPrefab = tower;
        isPlacingTower = true;

        //미리보기 생성
        placementPreview = Instantiate(towerPrefab);

        //미리보기 설정(충돌 비활성화 등)
        Collider[] colliders = placementPreview.GetComponentsInChildren<Collider>();
        foreach(Collider collider in colliders)
        {
            collider.enabled = false;
        }

        SetPreviewMaterial(validPlaceMentMaterial);
    }
    /// <summary>
    /// 배치 미리보기 업데이트
    /// </summary>
    private void UpdatePlacementPreview()
    {
        
    }
    /// <summary>
    /// 타워배치 후에도 경로가 존재하는지 확인
    /// </summary>
    private void TryPlaceTower()
    {

    }
    /// <summary>
    /// 모든적의 경로 재개산
    /// </summary>
    private void RecalculateAllEnemyPaths()
    {

    }
    /// <summary>
    /// 배치 취소
    /// </summary>
    public void CancelPlacement()
    {
        isPlacingTower = false;

        if(placementPreview != null)
        {
            Destroy(placementPreview);
            placementPreview = null;
        }
    }
    /// <summary>
    /// 미리보기 재질 설정
    /// </summary>
    private void SetPreviewMaterial(Material material)
    {
        if (placementPreview == null || material == null)
            return;

        Renderer[] renderers = placementPreview.GetComponentsInChildren<Renderer>();
        foreach(Renderer renderer in renderers)
        {
            renderer.material = material;
        }
    }
    /// <summary>
    /// 타워 제거
    /// </summary>
    public void RemoveTower(GameObject tower)
    {
        if(tower == null) return;

        Vector3 position = tower.transform.position;

        //gridMap.SetWalkable(position, true);

        Destroy(tower);

        Debug.Log($"Tower removed from {position}");
    }
}
