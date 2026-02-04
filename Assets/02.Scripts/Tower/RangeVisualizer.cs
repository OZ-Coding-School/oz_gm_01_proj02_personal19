using System.Collections.Generic;
using UnityEngine;

public class RangeVisualizer : MonoBehaviour
{
    private readonly GameObject tilePrefab;
    private readonly Transform parent;
    private readonly List<GameObject> spawned = new();

    public RangeVisualizer(GameObject prefab, Transform parent)
    {
        tilePrefab = prefab;
        this.parent = parent;
    }

    public void DrawRange(Vector2Int center, int width, int height, TowerDirection dir, GridMap grid)
    {
        Clear();

        var tiles = TowerRotationUtility.GetRangeTiles(center, width, height, dir);
        foreach(var tile in tiles)
        {
            PathNode node = grid.GetNode(tile);
            if (node == null)
            {
                continue;
            }

            GameObject obj = Instantiate(tilePrefab, node.worldPosition, Quaternion.identity, parent);
            spawned.Add(obj);
        }
    }
    public void Clear()
    {
        foreach(var obj in spawned)
            Destroy(obj);

        spawned.Clear();
    }
}
