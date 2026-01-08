using UnityEngine;
using System.Collections.Generic;

public class GridMap : MonoBehaviour
{
    [Header("Grid Setting")]
    public int gridWidth = 20;
    public int gridHeight = 20;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector3 gridOrigin = Vector3.zero;

    [Header("Visualization")]
    [SerializeField] private bool showGrid = true;
    [SerializeField] private Color walkableColor = Color.white;
    [SerializeField] private Color blockedColor = Color.red;

    private PathNode[,] grid;

    private void Awake()
    {
        InitializeGrid();
    }
    private void InitializeGrid()
    {
        grid = new PathNode[gridWidth, gridHeight];

        for(int x = 0; x<gridWidth; x++)
        {
            for(int z = 0; z<gridHeight; z++)
            {
                Vector3 worldPos = GetWorldPosition(x, z);
            }
        }
    }
    /// <summary>
    /// 그리드 좌표를 월드 좌표로 변환
    /// </summary>
    public Vector3 GetWorldPosition(int x, int z)
    {
        return gridOrigin + new Vector3(x * cellSize, 0, z * cellSize);
    }
    /// <summary>
    /// 월드 좌표를 그리드 좌표로 변환
    /// </summary>
    public Vector2Int GetGridPosition(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt((worldPos.x - gridOrigin.x) / cellSize);
        int z = Mathf.RoundToInt((worldPos.z - gridOrigin.z) / cellSize);

        x = Mathf.Clamp(x, 0, gridWidth - 1);
        z = Mathf.Clamp(z, 0, gridHeight - 1);

        return new Vector2Int(x, z);
    }
    /// <summary>
    /// 해당 위치가 통행 가능한지 체크(장애물 등 확인)
    /// </summary>
    private bool CheckWalkalbe(Vector3 worldPos)
    {
        Collider[] colliders = Physics.OverlapSphere(worldPos, cellSize * 0.4f);

        foreach(Collider collider in colliders)
        {
            if(collider.CompareTag("Obstacle"))
            {
                return false;
            }
        }

        return true;
    }
    /// <summary>
    /// 특정 위치의 노드 가져오기
    /// </summary>
    public PathNode GetNode(int x, int z)
    {
        if(x >= 0 && x < gridWidth && z >= 0 && z < gridWidth)
        {
            return grid[x,z];
        }
        return null;
    }
    /// <summary>
    /// 월드 좌표로 노드 가져오기
    /// </summary>
    public PathNode GetNode(Vector3 worldPos)
    {
        Vector2Int gridPos = GetGridPosition(worldPos);
        return null;
    }
    /// <summary>
    /// 특정 노드의 이웃 노드를 가져오기 (상하좌우, 선택적으로 대각선)
    /// <returns></returns>
    public List<PathNode> GetNeighbors(PathNode node, bool includeDiagonals = true)
    {
        List<PathNode> neighbors = new List<PathNode>();

        int x = node.gridPosition.x;
        int y = node.gridPosition.y;

        // 상하좌우
        CheckAndAddNeighbor(neighbors, x, y + 1);  // 위
        CheckAndAddNeighbor(neighbors, x, y - 1);  // 아래
        CheckAndAddNeighbor(neighbors, x - 1, y);  // 왼쪽
        CheckAndAddNeighbor(neighbors, x + 1, y);  // 오른쪽

        // 대각선
        if (includeDiagonals)
        {
            CheckAndAddNeighbor(neighbors, x - 1, y + 1);  // 왼쪽 위
            CheckAndAddNeighbor(neighbors, x + 1, y + 1);  // 오른쪽 위
            CheckAndAddNeighbor(neighbors, x - 1, y - 1);  // 왼쪽 아래
            CheckAndAddNeighbor(neighbors, x + 1, y - 1);  // 오른쪽 아래
        }
        return neighbors;
    }
    private void CheckAndAddNeighbor(List<PathNode> list, int x, int y)
    {
        PathNode node = GetNode(x, y);
        if(node != null && node.isWalkable)
        {
            list.Add(node);
        }
    }
    ///// <summary>
    ///// 타워 배치 시 해당 위치를 막힘으로 설정
    ///// </summary>
    //public void SetWalkable(Vector3 worldPos, bool isWalkable)
    //{
    //    PathNode node = GetNode(worldPos);
    //    if(node != null)
    //    {
    //        node.isWalkable = isWalkable;
    //    }
    //}
    /// <summary>
    /// 그리드 전체 재계산 (장애물 배치 / 제거 후)
    /// </summary>
    public void RefreshGrid()
    {
        for(int x= 0; x < gridWidth; x++)
        {
            for(int y = 0; y< gridHeight; y++)
            {
                Vector3 worldPos = GetWorldPosition(x, y);
                grid[x,y].isWalkable = CheckWalkalbe(worldPos);
            }
        }
    }
    private void OnDrawGizmos()
    {
        if (!showGrid || grid == null) return;

        for(int x = 0;  x<gridWidth; x++)
        {
            for(int y =0; y<gridHeight; y++)
            {
                Vector3 pos = GetWorldPosition(x, y);

                if (grid[x,y] != null)
                {
                    Gizmos.color = grid[x,y].isWalkable ? walkableColor : blockedColor;
                    Gizmos.DrawWireCube(pos, Vector3.one * cellSize * 0.9f);
                }
            }
        }
    }
}
