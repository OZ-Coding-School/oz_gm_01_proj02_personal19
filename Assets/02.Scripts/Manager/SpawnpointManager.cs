using UnityEngine;
using System.Collections.Generic;
using System.Threading;

public enum SpawnPointType
{
    Default,   // 기본 스폰
    Boss,      // 보스 전용
    Air,       // 공중 유닛 전용
    Special    // 특수 이벤트
}

public class SpawnPointManager : MonoBehaviour
{
    [Header("Spawn Points")]
    [SerializeField] private List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

    [Header("Auto Setup")]
    [SerializeField] private bool autoFindSpawnPoints = true;
    [SerializeField] private string spawnPointTag = "SpawnPoint";

    [Header("Settings")]
    [SerializeField] private bool showGizmos =true;

    private void Start()
    {
        if(autoFindSpawnPoints)
        {
            FindAllSpawnPoints();
        }

        ValidateSpawnPoints();
        ActivateVisualEffectrs();
    }

    /// <summary>
    /// 자동으로 스폰 포인트 찾기
    /// </summary>
    private void FindAllSpawnPoints()
    {
        GameObject[] spawnObjs = GameObject.FindGameObjectsWithTag(spawnPointTag);

        foreach(GameObject obj in spawnObjs)
        {
            bool exists = spawnPoints.Exists(sp => sp.transform == obj.transform);

            if(!exists)
            {
                SpawnPoint newPoint = new SpawnPoint
                {
                    pointName = obj.name,
                    transform = obj.transform,
                    type = SpawnPointType.Default,
                    isActive = true
                };
                spawnPoints.Add(newPoint);
            }
        }

        Debug.Log($"Found {spawnPoints.Count} spawn points");
    }

    /// <summary>
    /// 스폰 포인트 유효성 검사
    /// </summary>
    private void ValidateSpawnPoints()
    {
        for(int i = spawnPoints.Count - 1; i >= 0; i--)
        {
            if (spawnPoints[i].transform == null)
            {
                Debug.LogWarning($"Spawn points at index {i} has null transform, removing");
                spawnPoints.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 비주얼 이팩트 활성화
    /// </summary>
    private void ActivateVisualEffectrs()
    {
        foreach (SpawnPoint point in spawnPoints)
        {
            if(point.visualEffect != null && point.isActive)
            {
                point.visualEffect.SetActive(true);
            }
        }
    }

    /// <summary>
    /// 인덱스로 스폰 포인트 가져오기
    /// </summary>
    public SpawnPoint GetSpawnPoint(int index)
    {
        if(index >= 0 && index < spawnPoints.Count)
        {
            return spawnPoints[index];
        }

        Debug.LogWarning($"Invalid spawn point index: {index}");
        return spawnPoints.Count > 0? spawnPoints[0] : null;
    }

    /// <summary>
    /// 타입으로 스폰 포인트 가져오기
    /// </summary>
    public SpawnPoint GetSpawnPointByType(SpawnPointType type)
    {
        foreach(SpawnPoint point in spawnPoints)
        {
            if(point.type == type && point.isActive)
            {
                return point;
            }
        }

        // 해당 타입이 없으면 기본 포인트 반환
        return GetSpawnPoint(0);
    }

    /// <summary>
    /// 랜덤 스폰 포인트 가져오기
    /// </summary>
    public SpawnPoint GetRandomSpawnPoint()
    {
        List<SpawnPoint> activePoints = spawnPoints.FindAll(sp => sp.isActive);

        if(activePoints.Count > 0)
        {
            return activePoints[Random.Range(0, activePoints.Count)];
        }

        return spawnPoints.Count > 0 ? spawnPoints[0] : null;
    }
    /// <summary>
    /// 스폰 포인트 활성화/비활성화
    /// </summary>
    public void SetSpawnPointActive(int index, bool active)
    {
        if(index >= 0 && index < spawnPoints.Count)
        {
            spawnPoints[index].isActive = active;

            if (spawnPoints[index].visualEffect != null)
            {
                spawnPoints[index].visualEffect.SetActive(active);
            }
        }
    }

    /// <summary>
    /// 타입별 스폰 포인트 활성화/ 비활성화
    /// </summary>
    public void SetSpawnPointsByTypeActive(SpawnPointType type, bool active)
    {
        foreach(SpawnPoint point in spawnPoints)
        {
            if(point.type == type)
            {
                point.isActive = active;

                if(point.visualEffect != null)
                {
                    point.visualEffect.SetActive(active);
                }
            }
        }
    }

    /// <summary>
    /// 모든 스폰 포인트 활성화 / 비활성화
    /// </summary>
    public void SetAllSpawnPointsActive(bool active)
    {
        foreach(SpawnPoint point in spawnPoints)
        {
            point.isActive = active;

            if(point.visualEffect != null)
            {
                point.visualEffect.SetActive(active);
            }
        }
    }

    /// <summary>
    /// 스폰 포인트 추가
    /// </summary>
    public void AddSpawnPoint(Transform spawnTransform, SpawnPointType type = SpawnPointType.Default)
    {
        SpawnPoint newPoint = new SpawnPoint
        {
            pointName = spawnTransform.name,
            transform = spawnTransform,
            type = type,
            isActive = true
        };

        spawnPoints.Add(newPoint);
    }

    /// <summary>
    /// 스폰 포인트 제거
    /// </summary>
    public void RemoveSpawnPoint(int index)
    {
        if(index >= 0 && index < spawnPoints.Count)
        {
            spawnPoints.RemoveAt(index);
        }
    }

    public int SpawnPointCount => spawnPoints.Count;
    public List<SpawnPoint> AllSpawnPoints => new List<SpawnPoint>(spawnPoints);

    private void OnDrawGizmos()
    {
        if (!showGizmos) return;

        foreach(SpawnPoint point in spawnPoints)
        {
            if (point.transform == null) continue;

            Gizmos.color = point.isActive ? point.gizmosColor : Color.gray;
            Gizmos.DrawWireSphere(point.transform.position, point.gizmoSize);

            Vector3 iconPos = point.transform.position + Vector3.up * 2f;
#if UNITY_EDITOR
            UnityEditor.Handles.Label(iconPos, $"{point.pointName}\n{point.type}");
#endif
        }
    }
}