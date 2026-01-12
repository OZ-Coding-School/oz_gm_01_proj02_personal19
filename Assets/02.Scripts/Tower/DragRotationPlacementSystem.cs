using UnityEngine;

/// <summary>
/// 마우스 드래그 기반 타워 회전 배치 시스템
/// </summary>
public class DragRotationPlaceMentSystem : MonoBehaviour
{
    [Header("Refernces")]
    [SerializeField] private GridMap gridMap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private TowerPoolManager towerPoolManager;
    [SerializeField] private ObstaclePoolManager obstaclePoolManger;
    [SerializeField] private AStarPathfinding pathfinding;

    [Header("Placement Settings")]
    [SerializeField] private bool requirePathAfterPlacement = true;
    [SerializeField] private Material validPlacementMaterial;
    [SerializeField] private Material invalidPlacementMaterial;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSensitivity = 0.5f;
    [SerializeField] private float minDragDistance = 10f;
    [SerializeField] private bool snapToCardinalDirections =true;

    private PlacementMode currentMode = PlacementMode.None;
}