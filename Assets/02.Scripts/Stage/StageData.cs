using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/Stage/Stage Data")]
public class StageData : ScriptableObject
{
    [Header("Stage Info")]
    public string stageName;
    public int stageNumber;
    [TextArea(3,5)]
    public string stageDescription;
    public Sprite stageIcon;

    [Header("Map Settings")]
    public string mapSceneName;
    public Vector3 spawnPoint;
    public Vector3 targetPoint;
    public List<Vector3> alternativeSpawnPoints = new List<Vector3> ();

    [Header("Waves")]
    [Tooltip("일반 웨이브 목록")]
    public List<WaveData> waves = new List<WaveData>();

    [Tooltip("보스 웨이브가 (있을 경우)")]
    public BossWaveData bossWave;

    [Header("Difficulty")]
    [Range(1f, 3f)]
    public float difficultyMultiplier = 1f;

    [Tooltip("적 체력 배율")]
    [Range(0.5f, 3f)]
    public float healthMultiplier = 1f;

    [Tooltip("적 공격력 배율")]
    [Range(0.5f, 3f)]
    public float damaageMultiplier = 1f;

    [Tooltip("적 이동 속도 배율")]
    [Range(0.5f, 2f)]
    public float speedMultiplier = 1f;

    [Header("Player Resources")]
    [Tooltip("시작 포인트")]
    public int startingPoint = 10;

    [Tooltip("시작 라이프")]
    public int startingLives = 10;

    [Header("Victory Conditions")]
    [Tooltip("클리어 조건 - 모든 웨이브 클리어")]
    public bool requireBossKill = true;

    [Header("Rewards")]
    [Tooltip("스테이지 클리어 보상")]
    public int clearRewardScore = 500;

    [Header("Next Stage")]
    [Tooltip("다음 스테이지 데이터")]
    public StageData nextStage;

    public int TotalWaves
    {
        get
        {
            int count = waves.Count;
            if (bossWave != null) count++;
            return count;
        }
    }

    public bool HasBoss => bossWave != null && bossWave.bossStats != null;
}
