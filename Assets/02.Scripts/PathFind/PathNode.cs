using UnityEngine;

public class PathNode : MonoBehaviour
{
    public TerrainType terrainType;  // 각 노드가 어떤 지형인지 저장
    public Vector2Int gridPosition;  // 그리드 상의 위치
    public Vector3 worldPosition;    // 월드 공간 상의 위치
    public bool isWalkable;          // 통행 가능 여부

    // A* 알고리즘 변수들
    public int gCost; // 시작점으로부터의 거리 비용
    public int hCost; //목표 점까지의 추정 거리 비용
    public PathNode parent; // 경로 추적을 위한 부모 노드

    public int fCost => gCost + hCost; //총 비용

    public PathNode(Vector2Int gridPos, Vector3 worldPos, bool walkable)
    {
        gridPosition = gridPos; 
        worldPosition = worldPos;
        isWalkable = walkable;
        terrainType = TerrainType.Ground;
    }
    /// <summary>
    /// 노드를 리셋하여 재사용 가능하게 만듦
    /// </summary>
    public void Reset()
    {
        gCost = 0;
        hCost = 0;
        parent = null;
    }
}
