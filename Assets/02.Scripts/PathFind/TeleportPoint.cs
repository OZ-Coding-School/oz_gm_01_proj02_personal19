using UnityEngine;

/// <summary>
/// 순간이동 포인트 정보
/// </summary>
public class TeleportPoint : MonoBehaviour
{
    public Transform entrance;   //입구 위치
    public Transform exit;       //출구 위치
    public float activationRadius = 0.5f; //순간이동 활성화 범위
    public bool isActive = true;  //활성화 여부

    [Header("Visual Effects")]
    public GameObject entranceEffect;  //입구 이펙트
    public GameObject exitEffect;      //출구 이펙트

    /// <summary>
    /// 특정 위치가 입구 범위 내에 있는지 확인
    /// </summary>
    public bool IsInEntranceRange(Vector3 position)
    {
        if (!isActive || entrance == null) return false;
        return Vector3.Distance(position, entrance.position) <= activationRadius;
    }
}
