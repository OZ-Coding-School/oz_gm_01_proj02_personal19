using UnityEngine;

public enum EnemyRank
{
    Normal = 1,
    Elite = 1,
    Champion = 3,
    MiniBoss =3,
    Boss = 5
}

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Game/Enemy/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [Header("Basic Info")]
    public string enemyName;
    public string enemyID;
    public Sprite enemyIcon;

    [Header("Movement")]
    public MovementType movementType = MovementType.Ground;
    public float moveSpeed = 3f;
    public float rotationSpeed = 10f;

    [Header("Health")]
    public int maxHealth = 100;
    public int armor = 0;

    [Header("Combat")]
    public int attackDamage = 10;
    public int enemyArmor = 0;

    [Header("Rewards")]
    public int pointReward = 50;
    public int scoreReward = 10;

    [Header("Enemy Rank")]
    [Tooltip("적 등급(Normal, Elite, Boss 등)")]
    public EnemyRank enemyRank = EnemyRank.Normal;

    [Tooltip("목표 도달 시 플레이어에게 주는 데미지(방어 포인트 감소)")]
    public int defensePointDamage = 1;

    [Header("Special Abilities")]
    public bool canAttackTowers = false;
    public bool isFlying = false;
    public bool isBoss = false;
    public bool canTeleport=false;

    [Header("Visual")]
    public GameObject prefab;
    public float scale = 1f;
    public Color tintColor = Color.white;

    /// <summary>
    /// 실제 데미지 계산 (방어력 적용)
    /// </summary>
    public int CalculateDamage(int rawDamage)
    {
        int finalDamage = rawDamage - armor;
        return Mathf.Max(1, finalDamage); 
    }
}