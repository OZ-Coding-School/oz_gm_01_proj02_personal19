using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BossPhase
{
    [Header("Phase Info")]
    public string phaseName = "Phase 1";
    public int phaseNumber = 1;

    [Header("Health Trigger")]
    [Tooltip("이 페이즈 시작 체력 퍼센트(0~100)")]
    [Range(0, 100)]
    public float healthPercentTrigger = 100f;

    [Header("Behavior Changes")]
    [Tooltip("이동 속도 배율 (0~100)")]
    public float speedMultiplier = 1f;

    [Tooltip("공격 속도 배율")]
    public float attackSpeedMultiplier = 1f;

    [Tooltip("이 페이즈에서 사용할 패턴들")]
    public List<BossPattern> patterns = new List<BossPattern>();

    [Header("Visual Changes")]
    public Color phaseColor = Color.white;
    public GameObject phaseEffectPrefab;
    public string phaseStartAnimation;
}
/// <summary>
/// 보스 패턴 타입
/// </summary>
public enum BossPatternType
{
    Teleport,           // 순간이동
    SummonMinions,      // 부하 소환
    AreaAttack,         // 광역 공격
    ChargeAttack,       // 돌진 공격
    LaserBeam,          // 레이저 빔
    MoveToPosition,     // 특정 위치로 이동
    Pause,              // 정지
    ShieldUp,           // 방어막
    Berserk,            // 광폭화
    Custom              // 커스텀 패턴
}
/// <summary>
/// 보스 패턴 데이터
/// </summary>
[System.Serializable]
public class BossPattern
{
    [Header("Pattern Info")]
    public string patternName;
    public BossPatternType patternType;

    [Header("Trigger")]
    [Tooltip("패턴 사용 조건 (체력%)")]
    [Range(0, 100)]
    public float healthPercentTrigger = 100f;

    [Tooltip("패턴 사용 쿨타운")]
    public float cooldown = 5f;

    [Tooltip("패턴 우선 순위 (높을수록 우선")]
    public int priority = 1;

    [Header("Execution")]
    [Tooltip("패턴 실행 시간")]
    public float duration = 2f;

    [Tooltip("패턴 실행 중 이동 불가")]
    public bool lockMovement = true;

    [Header("Teleport Settings")]
    [Tooltip("순간이동 목표 지점들")]
    public List<Vector3> teleportPositions = new List<Vector3>();

    [Header("순간이동 후 대기 시간")]
    public float teleportDelay = 0.5f;

    [Header("Summon Settings")]
    [Tooltip("소환할 적 능력치")]
    public List<EnemyStats> summonEnemies = new List<EnemyStats>();

    [Tooltip("소환할 적 수")]
    public int summonCount = 3;

    [Tooltip("소환 위치(상대적)")]
    public List<Vector3> summonOffsets = new List<Vector3>();

    [Header("Attack Settings")]
    [Tooltip("공격 데미지")]
    public int damage = 50;

    [Tooltip("공격 범위")]
    public float attackRadius = 3f;

    [Tooltip("공격 대상 (타워/플레이어 기지")]
    public bool targetTowers = true;

    [Header("Move Settings")]
    [Tooltip("이동할 위치")]
    public Vector3 moveToPosition;

    [Tooltip("이동 속도 배율")]
    public float moveSpeedMultiplier = 1.5f;

    [Header("Effects")]
    public GameObject patternEffectPrefab;
    public AudioClip patternSound;
    public string animationTrigger;
}

/// <summary>
/// 보스 능력치 데이터
/// </summary>
public class BossStats : MonoBehaviour
{
    [Header("Basic Info")]
    public string bossName;
    public string bossID;
    [TextArea(3, 5)]
    public string bossDescription;
    public Sprite bossIcon;

    [Header("Apperance")]
    public GameObject prefab;
    public float scale = 2f;
    public Color baseColor = Color.red;

    [Header("Stats")]
    public int maxHealth = 5000;
    public float armor = 50;
    public float moveSpeed = 2f;

    [Header("Combat")]
    public int attackDamage = 30;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public bool canAttackTowers = true;

    [Header("Phases")]
    [Tooltip("보스 페이지 목록(체력 단계별")]
    public List<BossPhase> phases = new List<BossPhase>();

    [Header("Death")]
    public GameObject deathEffectPrefab;
    public AudioClip deathSound;
    public float deathDelay = 2f; //사망 연출 시간

    /// <summary>
    /// 체력 퍼센트에 따른 현재 페이즈 가져오기
    /// </summary>
    public BossPhase GetCurrnetPhase(float healthPercent)
    {
        BossPhase currentPhase = null;

        foreach(BossPhase phase in phases)
        {
            if(healthPercent <= phase.healthPercentTrigger)
            {
                if(currentPhase == null || phase.healthPercentTrigger < currentPhase.healthPercentTrigger)
                {
                    currentPhase = phase;
                }
            }
        }
        return currentPhase ?? (phases.Count > 0 ? phases[0] : null);
    }
}
