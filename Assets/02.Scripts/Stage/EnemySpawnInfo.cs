using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemySpaa", menuName = "Game/Stage/Enemy Spawn Info")]
public class EnemySpawnInfo : ScriptableObject
{
    [Tooltip("스폰할 적 능력치")]
    public EnemyStats enemyStats;

    [Tooltip("스폰 기간(웨이브 시작 후 초)")]
    public float spawnTime;

    [Tooltip("스폰 위치 인덱스 (여러 스폰 포인트가 있을 경우)")]
    public int spawnPointIndex = 0;

    [Tooltip("이동 시작까지 대기 시간")]
    public float waitBeforeMove = 0f;

    [Tooltip("중간 정지 지점들 (월드 좌표)")]
    public List<Vector3> pausePoints = new List<Vector3>();

    [Tooltip("각 정지 지점에서 대기 시간")]
    public List<float> pauseDurations = new List<float>();
}