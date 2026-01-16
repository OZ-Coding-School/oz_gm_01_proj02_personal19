using System.Collections.Generic;
using UnityEngine;

public class TowerPoolManager : MonoBehaviour
{
    [System.Serializable]
    public class TowerPoolData
    {
        public TowerData towerData;
        public int initialPoolSize = 5;
        public bool canGrow = true;
    }

    [Header("Tower Pools")]
    [SerializeField] private List<TowerPoolData> towerPools = new List<TowerPoolData>();

    [Header("Settings")]
    [SerializeField] private Transform poolParent;

    private Dictionary<string, ObjectPool<Tower>> pools = new Dictionary<string, ObjectPool<Tower>>();
    private List<Tower> activeTowers = new List<Tower>();

    private void Awake()
    {
        if(poolParent == null)
        {
            GameObject parent = new GameObject("TowerPools");
            poolParent = parent.transform;
        }

        InitializePools();
    }
    private void InitializePools()
    {
        foreach(TowerPoolData poolData in towerPools)
        {
            if(poolData.towerData == null || poolData.towerData.prefab == null)
            {
                Debug.LogWarning($"Invalid tower pool data, skipping...");
                continue;
            }

            string key = poolData.towerData.towerName;

            if(pools.ContainsKey(key))
            {
                Debug.LogWarning($"Duplicate tower pool key: {key}");
                continue;
            }
        }
    }
    public Tower SpawnTower(string towerName, Vector3 position, TowerDirection direction,Vector2Int gridPos, GridMap gridMap)
    {
        if(!pools.ContainsKey(towerName))
        {
            Debug.LogError($"Tower pool not found: {towerName}");
            return null;
        }
        Tower tower = pools[towerName].Get(position, TowerRotationUtility.DirectionToQuaternion(direction));

        if(tower != null)
        {
            TowerData data = towerPools.Find(p => p.towerData.towerName == towerName)?.towerData;
            if(data != null)
            {
                tower.Initialize(data, gridPos, direction, gridMap);
                activeTowers.Add(tower);
            }
        }

        return tower;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="tower"></param>
    public void ReturnTower(Tower tower)
    {
        if(tower == null) return;

        activeTowers.Remove(tower);

        string key = tower.Data.towerName;
        if(pools.ContainsKey(key))
        {
            pools[key].Return(tower);
        }
        else
        {
            Debug.LogWarning($"Pool not found for tower: {key}, destorying instead");
            Destroy(tower.gameObject);
        }
    }

    /// <summary>
    /// 모든 타워 반환
    /// </summary>
    public void ReturnAllTowers()
    {
        // 복사본 생성(리스트가 수정되므로)
        List<Tower> towersToReturn = new List<Tower>(activeTowers);

        foreach(Tower tower in towersToReturn)
        {
            ReturnTower(tower);
        }
    }

    /// <summary>
    /// 특정 위치의 타워 찾기
    /// </summary>
    public Tower GetTowerAt(Vector2Int gridPosition)
    {
        return activeTowers.Find(t => t.GridPostion == gridPosition);
    }

    /// <summary>
    /// 타워 풀 추가
    /// </summary>
    public void AddTowerPool(TowerData towerData, int initialSize = 5, bool canGrow = true)
    {
        if(towerData == null || pools.ContainsKey(towerData.towerName))
        {
            Debug.LogWarning($"Cannot Add tower pool: {towerData?.towerName}");
            return;
        }

        ObjectPool<Tower> pool = new ObjectPool<Tower>(
            towerData.prefab,
            initialSize,
            poolParent,
            canGrow
            );

        pools.Add(towerData.towerName, pool);

        TowerPoolData poolData = new TowerPoolData
        {
            towerData =towerData,
            initialPoolSize = initialSize,
            canGrow = canGrow
        };
        towerPools.Add(poolData);
    }

    /// <summary>
    /// 풀 정보 가져오기
    /// </summary>
    public void GetPoolInfo(string towerName, out int total, out int available, out int active)
    {
        total = available = active = 0;

        if(pools.ContainsKey(towerName))
        {
            ObjectPool<Tower> pool = pools[towerName];
            total = pool.TotalCount;
            available = pool.AvailableCount;
            active = pool.ActiveCount;
        }
    }

    public void ResizePool(string towerName, int newSize)
    {
        if(pools.ContainsKey(towerName))
        {
            pools[towerName].Resize(newSize);
        }
    }

    public int ActiveTowerCount => activeTowers.Count;
    public List<Tower> ActiveTowers => new List<Tower>(activeTowers);
    public List<string> AvailableTowerTypes => new List<string>(pools.Keys);
}