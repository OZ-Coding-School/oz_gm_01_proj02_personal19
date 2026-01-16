using UnityEngine;
using System.Collections.Generic;

public class TeleportPointManager : MonoBehaviour
{
    [Header("Teleport Points")]
    [SerializeField] private List<TeleportPoint> teleportPoints = new List<TeleportPoint>();

    [Header("Auto Setup")]
    [SerializeField] private bool autoFindTeleportPoints = true;

    [Header("Visual Settings")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color entranceColor = Color.blue;
    [SerializeField] private Color exitColor = Color.green;
    [SerializeField] private Color connectionColor = Color.yellow;

    private void Start()
    {
        if(autoFindTeleportPoints)
        {
            FindAllTeleportPoints();
        }

        ValidateTeleportPoints();
    }

    /// <summary>
    /// 씬에서 모든 순간이동 포인트 찾기
    /// </summary>
    private void FindAllTeleportPoints()
    {
        GameObject[] entrances = GameObject.FindGameObjectsWithTag("TeleportEntrance");

        foreach(GameObject entrance in entrances)
        {
            TeleportPointData data = entrance.GetComponent<TeleportPointData>();

            if (data != null && data.exitTransform != null)
            {
                TeleportPoint tp = new TeleportPoint
                {
                    entrance = entrance.transform,
                    exit = data.exitTransform,
                    activationRadius = data.activationRadius,
                    isActive = true
                };

                teleportPoints.Add(tp);
            }
        }

        Debug.Log($"Found {teleportPoints.Count} teleport points");
    }

    /// <summary>
    /// 순간이동 포인트 유효성 검사
    /// </summary>
    private void ValidateTeleportPoints()
    {
        for (int i = teleportPoints.Count - 1; i >= 0; i--)
        {
            TeleportPoint tp = teleportPoints[i];

            if(tp.entrance == null || tp.exit == null)
            {
                Debug.LogWarning($"Invalid teleport point at index {i}, removing...");
                teleportPoints.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 순간이동 포인트 목록 가져오기
    /// </summary>
    public List<TeleportPoint> GetTeleportPoints()
    {
        return new List<TeleportPoint>(teleportPoints);
    }

    /// <summary>
    /// 특정 위치에서 가장 가까운 순간이동 포인트 찾기
    /// </summary>
    public TeleportPoint FindNearestTeleportPoint(Vector3 position)
    {
        TeleportPoint nearest = null;
        float minDistance = float.MaxValue;

        foreach(TeleportPoint tp in teleportPoints)
        {
            if(!tp.isActive || tp.entrance == null) continue;

            float distance = Vector3.Distance(position, tp.entrance.position);
            if(distance < minDistance)
            {
                minDistance = distance;
                nearest = tp;
            }
        }

        return nearest;
    }

    /// <summary>
    /// 순간이동 포인트 추가ㅣ
    /// </summary>
    public void AddTeleportPoint(Transform entrance, Transform exit, float randius = 0.5f)
    {
        TeleportPoint tp = new TeleportPoint
        {
            entrance = entrance,
            exit = exit,
            activationRadius = randius,
            isActive = true
        };

        teleportPoints.Add(tp);
    }

    /// <summary>
    /// 순긴이동 포인트 제거
    /// </summary>
    /// <param name="point"></param>
    public void RemoveTeleportPoint(TeleportPoint point)
    {
        teleportPoints.Remove(point);
    }

    /// <summary>
    /// 모든 순간이동 포인트 활성화/비활성화
    /// </summary>
    public void SetAllActive(bool active)
    {
        foreach(TeleportPoint tp in teleportPoints)
        {
            tp.isActive = active;
        }
    }
    
    /// <summary>
    /// 특정 순간이동 포인트 활성화/비활성화
    /// </summary>
    public void SetTelportActive(int index, bool active)
    {
        if(index >= 0 && index < teleportPoints.Count)
        {
            teleportPoints[index].isActive = active;
        }
    }

    /// <summary>
    /// Gizmos로 순간이동 포인트 시각화
    /// </summary>
    private void OnDrawGizmos()
    {
        if(!showGizmos) return;

        foreach(TeleportPoint tp in teleportPoints)
        {
            if(tp.entrance == null || tp.exit == null) continue;

            Gizmos.color = tp.isActive ? entranceColor : Color.gray;
            Gizmos.DrawWireSphere(tp.entrance.position, tp.activationRadius);
            Gizmos.DrawSphere(tp.entrance.position, 0.2f);

            Gizmos.color = tp.isActive ? exitColor : Color.gray;
            Gizmos.DrawWireSphere(tp.exit.position, 0.3f);
            Gizmos.DrawSphere(tp.exit.position, 0.2f);

            Gizmos.color = tp.isActive ? connectionColor : Color.gray;
            Gizmos.DrawLine(tp.entrance.position, tp.exit.position);

            Vector3 direction = (tp.exit.position - tp.entrance.position).normalized;
            Vector3 arroPos = tp.entrance.position + direction * 0.5f;
            DrawArrow(arroPos, direction, 0.3f);
        }
    }
    
    /// <summary>
    /// 화살표 그리기 핼퍼 함수
    /// </summary>
    private void DrawArrow(Vector3 position, Vector3 direction, float size)
    {
        Vector3 right = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 + 20, 0) * Vector3.forward;
        Vector3 left = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 180 - 20, 0) * Vector3.forward;

        Gizmos.DrawRay(position, right * size);
        Gizmos.DrawRay(position, left * size);
    }
}