using System.Collections.Generic;
using UnityEngine;

public class ObstaclePoolManager : MonoBehaviour
{
    [System.Serializable]
    public class ObstaclePoolData
    {
        public string obstacleName;
        public GameObject prefab;
        public int initialPoolSize = 10;
        public bool canGrow = true;
    }

    [Header("Obstacle Pools")]
    [SerializeField] private List<ObstaclePoolData> obstaclePools = new();

    [Header("Settings")]
    [SerializeField] private Transform poolParent;

    private Dictionary<string, ObjectPool<Obstacle>> pools = new();
    private List<Obstacle> activeObstacles = new();

    private void Awake()
    {
        //풀 부모 생성
        if(poolParent == null)
        {
            GameObject parent = new GameObject("ObstaclePools");
            poolParent = parent.transform;
        }

        InitializePools();
    }

    /// <summary>
    /// 모든 장애물 풀 초기화
    /// </summary>
    private void InitializePools()
    {
        foreach(ObstaclePoolData poolData in obstaclePools)
        {
            if(poolData.prefab == null)
            {
                Debug.LogWarning($"Invalid obstacle pool data: {poolData.obstacleName}");
                continue;
            }

            if(pools.ContainsKey(poolData.obstacleName))
            {
                Debug.LogWarning($"Duplicate Obstacle pool key: {poolData.obstacleName}");
                continue;
            }
            ObjectPool<Obstacle> pool = new ObjectPool<Obstacle>(
                poolData.prefab,
                poolData.initialPoolSize,
                poolParent,
                poolData.canGrow
                );

            pools.Add(poolData.obstacleName, pool);

            Debug.Log($"Initialized obstacle pool: {poolData.obstacleName} with {poolData.initialPoolSize} object");
        }
    }

    /// <summary>
    /// 장애물 스폰
    /// </summary>
    public Obstacle SpawnObstacle(string obstacleName, Vector3 position, Vector2Int gridPos,GridMap gridMap)
    {
        if(!pools.ContainsKey(obstacleName))
        {
            Debug.LogError($"Obstacle pool not found: {obstacleName}");
            return null;
        }

        Obstacle obstacle = pools[obstacleName].Get(position, Quaternion.identity);

        if(obstacle != null)
        {
            obstacle.Initialize(gridPos, gridMap);
            activeObstacles.Add(obstacle);
        }

        return obstacle;
    }

    /// <summary>
    /// 장애물 반환
    /// </summary>
    public void ReturnObstacle(Obstacle obstacle)
    {
        if (obstacle == null) return;

        activeObstacles.Remove(obstacle);

        string key = obstacle.ObstacleName;
        if(pools.ContainsKey(key))
        {
            pools[key].Return(obstacle);
        }
        else
        {
            Debug.LogWarning($"Pool not found for obstacle: {key}, destroying instead");
            Destroy(obstacle.gameObject);
        }
    }

    /// <summary>
    /// 모든 장애물 반환
    /// </summary>
    public void ReturnAllObstacles()
    {
        List<Obstacle> obstaclesToReturn = new();
        
        foreach(Obstacle obstacle in obstaclesToReturn)
        {
            ReturnObstacle(obstacle);
        }
    }

    /// <summary>
    /// 특정 위치의 장애물 찾기
    /// </summary>
    public Obstacle GetObstacleAt(Vector2Int gridPostion)
    {
        return activeObstacles.Find(o => o.GridPosition == gridPostion);
    }

    /// <summary>
    /// 장애물 풀 추가(런타임)
    /// </summary>
    public void AddObstaclePool(string obstacleName, GameObject prefab, int initialiSize = 10, bool canGrow =true)
    {
        if (prefab == null || pools.ContainsKey(obstacleName))
        {
            Debug.LogWarning($"Cannot add obstacle pool: {obstacleName}");
            return;
        }

        ObjectPool<Obstacle> pool = new ObjectPool<Obstacle>(
            prefab,
            initialiSize,
            poolParent,
            canGrow
            );

        pools.Add(obstacleName, pool);

        ObstaclePoolData poolData = new ObstaclePoolData
        {
            obstacleName = obstacleName,
            prefab = prefab,
            initialPoolSize = initialiSize,
            canGrow = canGrow
        };
        obstaclePools.Add(poolData);
    }

    /// <summary>
    /// 풀 정보 가져오기
    /// </summary>
    public void GetPoolInfo(string obstacleName, out int total, out int available, out int active)
    {
        total = available = active = 0;

        if(pools.ContainsKey(obstacleName))
        {
            ObjectPool<Obstacle> pool = pools[obstacleName];
            total = pool.TotalCount;
            available = pool.AvailableCount;
            active = pool.ActiveCount;
        }
    }

    /// <summary>
    /// 풀 크기 조정
    /// </summary>
    public void ResizePool(string obstacleName, int newSize)
    {
        if(pools.ContainsKey(obstacleName))
        {
            pools[obstacleName].Resize(newSize);
        }
    }

    public int ActiveObstacleCount => activeObstacles.Count;
    public List<Obstacle> ActiveObstacles => new List<Obstacle>(activeObstacles);
    public List<string> AvailableObstacleTypes => new List<string>(pools.Keys);
}
