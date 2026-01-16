using UnityEngine;

public class TeleportPointData : MonoBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("순간이동 출구 Transfomr")]
    public Transform exitTransform;

    [Tooltip("순간이동 활성화 반경")]
    [Range(0.1f, 5f)]
    public float activationRadius = 0.5f;

    [Header("Visual Feedback")]
    [Tooltip("입구 파티클 이펙트")]
    public GameObject entranceParticle;

    [Tooltip("출구 파티클 이펙트")]
    public GameObject exitParticle;

    private void Start()
    {
        if(entranceParticle != null)
        {
            entranceParticle.SetActive(true);
        }

        if(exitParticle != null && exitTransform != null)
        {
            GameObject exitEffect = Instantiate(exitParticle, exitTransform.position, Quaternion.identity);
            exitEffect.transform.SetParent(exitTransform);
        }
    }

    //출구 위치 설정
    public void SetExit(Transform exit)
    {
        exitTransform = exit;
    }

    /// <summary>
    /// Gizmos로 황설화 범위 표시
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere (transform.position, activationRadius);

        if (exitTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, exitTransform.position);
            Gizmos.DrawWireSphere(exitTransform.position, 0.5f);
        }
    }
}
