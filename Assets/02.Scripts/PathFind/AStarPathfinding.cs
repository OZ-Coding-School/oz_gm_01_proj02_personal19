using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AStarPathfinding : MonoBehaviour
{
    [SerializeField] private GridMap gridMap;

    private void Awake()
    {
        if(gridMap ==null)
        {
            gridMap = GetComponent<GridMap>();
        }
    }
    public List<Vector3> FindPath(Vector3 startPos, Vector3 targetPos)
    {
        PathNode startNode = gridMap.GetNode(startPos);
        PathNode targetNode = gridMap.GetNode(targetPos);

        if (startNode == null || targetNode == null || !targetNode.isWalkable)
        {
            Debug.LogWarning("Invalid Start or target position for pathFinding");
            return null;
        }
        // Open List : 탐색할 노드들
        List<PathNode> openList = new();
        // Closed Set : 이미 탐색한 노드들
        HashSet<PathNode> closedSet = new HashSet<PathNode>();

        ResetNodes();
        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);
        openList.Add(startNode);

        while(openList.Count > 0)
        {
            //fCost가 가장 낮은 노드 선택
            PathNode currentNode = GetLowestFCostNode(openList);

            //목표 도달
            if(currentNode == null)
            {
                return RetracePath(startNode, targetNode);
            }

            openList.Remove(currentNode);
            closedSet.Add(currentNode);

            //이웃 노드들 탐색
            foreach(PathNode neighbor in gridMap.GetNeighbors(currentNode))
            {
                if(closedSet.Contains(neighbor))
                {
                    continue;
                }

                // 새로운 경로의 비용 계산
                int newGCost = currentNode.gCost + GetDistance(currentNode, neighbor);

                // 더 나은 경로를 찾았거나 처음 방문하는 노드
                if(newGCost < neighbor.gCost || !openList.Contains(neighbor))
                {
                    neighbor.gCost = newGCost;
                    neighbor.hCost = GetDistance(neighbor, targetNode);
                    neighbor.parent = currentNode;

                    if(!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);
                    }
                }
            }
        }
        Debug.LogWarning("No path found!");
        return null;
    }
    /// <summary>
    /// fCost가 가장 낮은 노드 찾기
    /// </summary>
    private PathNode GetLowestFCostNode(List<PathNode> nodeList)
    {
        PathNode lowestNode = nodeList[0];

        for(int i = 1; i< nodeList.Count; i++)
        {
            if (nodeList[i].fCost < lowestNode.fCost ||
                (nodeList[i].fCost == lowestNode.fCost && nodeList[i].hCost < lowestNode.hCost))
            {
                lowestNode = nodeList[i];
            }
        }

        return lowestNode;
    }
    private int GetDistance(PathNode nodeA, PathNode nodeB)
    {
        int distX = Mathf.Abs(nodeA.gridPosition.x - nodeB.gridPosition.x);
        int distY = Mathf.Abs(nodeA.gridPosition.y - nodeB.gridPosition.y);

        // 대각선 거리 계산
        if(distX > distY)
        {
            return 14 * distY + 10 * (distX - distY);
        }
        return 14 * distX + 10 * (distY - distX);
    }
    /// <summary>
    /// 부모 노드를 따라가며 경로 추적
    /// </summary>
    private List<Vector3> RetracePath(PathNode startNode, PathNode endNode)
    {
        List<PathNode> nodePath = new();
        PathNode currentNode = endNode;

        while (currentNode != startNode)
        {
            nodePath.Add(currentNode);
            currentNode = currentNode.parent;
        }
        nodePath.Reverse();

        List<Vector3> waypoints = nodePath.Select(Node => Node.worldPosition).ToList();

        waypoints = SimplifyPath(waypoints);
        
        return waypoints;
    }
    private List<Vector3> SimplifyPath(List<Vector3> path)
    {
        if (path.Count <= 2) return path;

        List<Vector3> simplifiedPath = new();
        Vector2 directionOld = Vector2.zero;

        simplifiedPath.Add(path[0]);

        for(int i = 1; i < path.Count; i++)
        {
            Vector2 directionNew = new Vector2(
                path[i].x - path[i -1].x,
                path[i].z - path[i-1].z
                ).normalized;

            //방향이 바뀌면 웨이포인트 추가
            if(directionNew != directionOld)
            {
                simplifiedPath.Add(path[i]);
            }

            directionOld = directionNew;
        }

        simplifiedPath.Add(path[path.Count - 1]);

        return simplifiedPath;
    }
    /// <summary>
    /// 모든 노드 리셋
    /// </summary>
    private void ResetNodes()
    {
        for (int x = 0; x < gridMap.gridWidth; x++)
        {
            for(int y = 0; y<gridMap.gridHeight; y++)
            {
                PathNode node = gridMap.GetNode(x, y);
                if (node != null)
                {
                    node.Reset();
                }
            }
        }
    }
}
