using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlacementController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GridMap gridMap;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private TowerPoolManager towerPool;

    [Header("Preview")]
    [SerializeField] private PreviewTower previewPrefab;
    [SerializeField] private Material validMaterial;
    [SerializeField] private Material invalidMaterial;
    [SerializeField] private GameObject rangeTilePrefab;

    private TowerUIData currentTower;
    private PreviewTower preview;
    private PathNode currentNode;
    private TowerDirection direction = TowerDirection.North;

    private RangeVisualizer rangeVisualizer;
    public bool IsPlacing => currentTower != null;

    private void Awake()
    {
        mainCamera = mainCamera != null ? mainCamera : Camera.main;
    }
    private void Update()
    {
        if(!IsPlacing) return;

        UpdatePreview();

        if (Input.GetKeyDown(KeyCode.E))
            Rotate(true);

        if(Input.GetKeyDown(KeyCode.R))
            Rotate(false);

        if (Input.GetMouseButtonDown(0))
            TryPlace();

        if(Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            Cancel();
    }
    public void BeginPlacement(TowerUIData data)
    {
        Cancel();

        currentTower = data;
        direction = TowerDirection.North;

        preview = Instantiate(previewPrefab);
        rangeVisualizer = new RangeVisualizer(rangeTilePrefab, preview.RangeRoot);
    }

    public void Cancel()
    {
        if (preview != null)
        {
            Destroy(preview.gameObject);
        }

        currentTower = null;
        preview = null;
        rangeVisualizer?.Clear();
    }
    public void UpdatePreview()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
            return;

        currentNode = gridMap.GetNode(hit.point);
        if (currentNode == null) return;

        preview.transform.position = currentNode.worldPosition;
        preview.transform.rotation = TowerRotationUtility.DirectionToQuaternion(direction);

        bool valid = CanPlace(currentNode);
        preview.SetMaterial(valid ? validMaterial : invalidMaterial);

        rangeVisualizer.DrawRange(
            currentNode.gridPosition,
            currentTower.towerData.rangeWidth, 
            currentTower.towerData.rangeHeight, 
            direction, 
            gridMap
            );
    }
    private bool CanPlace(PathNode node)
    {
        if(towerPool.GetTowerAt(node.gridPosition) != null)
            return false;

        if(!GameManager.Instance.HasPoint(currentTower.towerData.buildCost))
            return false;

        return true;
    }

    private void TryPlace()
    {
        if(!CanPlace(currentNode)) return;

        GameManager.Instance.SpendPoint(currentTower.towerData.buildCost);

        towerPool.SpawnTower(
            currentTower.towerData.towerName,
            currentNode.worldPosition,
            direction,
            currentNode.gridPosition,
            gridMap
            );

        Cancel();
    }
    private void Rotate(bool cw)
    {
        direction = cw ? TowerRotationUtility.RotateClockwise(direction) : TowerRotationUtility.RotateCounterClockwise(direction);
    }
}
