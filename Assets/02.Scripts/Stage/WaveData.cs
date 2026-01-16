using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 웨이브 데이터
/// </summary>
[CreateAssetMenu(fileName = "WaveData", menuName = "Game/Stage/Wave Data")]
public class WaveData : ScriptableObject
{
    [Header("Wave Info")]
    public string waveName;
    public int waveNumber;

    [Header("Spawn Settings")]
    [Tooltip("이 웨이브의 적 스폰 정보")]
    public List<EnemySpawnInfo> enemySpawn = new List<EnemySpawnInfo>();

    [Header("Timing")]
    [Tooltip("다음 웨이브까지 대기 시간")]
    public float nextWaveDelay = 5f;

    [Header("Rewards")]
    [Tooltip("웨이브 완료 보너스 포인트")]
    public int bonusPoint = 30;
}