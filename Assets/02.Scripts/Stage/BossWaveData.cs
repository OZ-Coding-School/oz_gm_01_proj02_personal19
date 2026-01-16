using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BossWaveData", menuName = "Game/Stage/Boss Wave Data")]
public class BossWaveData : WaveData
{
    [Header("Boss Settings")]
    [Tooltip("보스 능력치")]
    public BossStats bossStats;

    [Tooltip("보스 스폰 시간")]
    public float bossSpawnTime = 0f;

    [Tooltip("보스와 함께 나오는 일반 적들")]
    public List<EnemySpawnInfo> supportEnemies =new List<EnemySpawnInfo>();
}