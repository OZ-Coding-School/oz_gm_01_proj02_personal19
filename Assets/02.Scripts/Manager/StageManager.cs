using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [Header("Stage Data")]
    [SerializeField] private StageData currentStageData;

    [Header("Spawn Points")]
    [SerializeField] private SpawnPointManager spawnPointManager;

    [Header("References")]
    [SerializeField] private Transform targetDestination;

    [Header("Stats")]
    private int currentWaveIndex = 0;
    private bool isSpawningWave = false;
    private bool stageCompleted = false;
    private bool bossFightActive =false;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private BossController activeBoss;

    [Header("Events")]
    public System.Action<int> OnWaveStart;
    public System.Action<int> OnWavecomplete;
    public System.Action OnStageComplete;
    public System.Action OnStageFailed;
    public System.Action OnBossSpawn;
    public System.Action OnBossDefeeated;

    private void Start()
    {
        InitailizeStage();
    }
    private void Update()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
    }

    /// <summary>
    /// 스테이지 초기화
    /// </summary>
    private void InitailizeStage()
    {
        if(currentStageData == null)
        {
            Debug.LogError("No stage data assigned!");
            return;
        }

        if(spawnPointManager == null)
        {
            spawnPointManager = FindObjectOfType<SpawnPointManager>();
        }

        if(targetDestination == null)
        {
            GameObject targetObj = GameObject.FindGameObjectWithTag("EnemyTarget");
            if(targetObj != null)
            {
                targetDestination = targetObj.transform;
            }
        }

        if(GameManager.Instance != null)
        {
            GameManager.Instance.SetPoint(currentStageData.startingPoint);
            GameManager.Instance.SetLives(currentStageData.startingLives);
        }

        Debug.Log($"Stage {currentStageData.stageName} initialized");
        Debug.Log($"Total waves: {currentStageData.TotalWaves}");
    }

    /// <summary>
    /// 스테이지 시작
    /// </summary>
    public void StartStage()
    {
        if(currentStageData.waves.Count > 0)
        {
            StartNextWave();
        }
    }

    /// <summary>
    /// 다음 웨이브 시작
    /// </summary>
    public void StartNextWave()
    {
        if (isSpawningWave || stageCompleted) return;

        //일반 웨이브
        if(currentWaveIndex < currentStageData.waves.Count)
        {
            StartCoroutine(SpawnWave(currentStageData.waves[currentWaveIndex]));
        }
        // 보스 웨이브
        else if(currentStageData.HasBoss && !bossFightActive)
        {
            StartCoroutine(SpawnBossWave(currentStageData.bossWave));
        }
        else
        {
            CompleteStage();
        }
    }

    /// <summary>
    /// 웨이브 스폰
    /// </summary>
    private IEnumerator SpawnWave(WaveData wave)
    {
        isSpawningWave = true;
        currentWaveIndex++;

        Debug.Log($"Starting Wave {wave.waveNumber}: {wave.waveName}");
        OnWaveStart?.Invoke(wave.waveNumber);

        float waveStartTime = Time.time;

        // 적 스폰
        foreach(EnemySpawnInfo spawnInfo in wave.enemySpawn)
        {
            // 스폰 시간까지 대기
            float elapsedTime = Time.time - waveStartTime;
            float waitTime = spawnInfo.spawnTime - elapsedTime;

            if (waitTime > 0)
            {
                yield return new WaitForSeconds(waitTime);
            }

            // 적 스폰
            SpawnEnemy(spawnInfo);
        }

        isSpawningWave = false;

        // 모든 적이 처리될 때까지 대기
        while(activeEnemies.Count > 0)
        {
            yield return new WaitForSeconds(0.5f);
        }

        // 웨이브 완료
        CompleteWave(wave);
    }

    /// <summary>
    /// 보스 웨이브 스폰
    /// </summary>
    private IEnumerator SpawnBossWave(BossWaveData bossWave)
    {
        isSpawningWave = true;
        bossFightActive = true;

        Debug.Log($"Boss Wave: {bossWave.waveName}");
        OnWaveStart?.Invoke(bossWave.waveNumber);

        float waveStartTime = Time.time;

        // 보스 스폰 대기
        yield return new WaitForSeconds(bossWave.bossSpawnTime);

        // 보스 스폰
        SpawnBoss(bossWave.bossStats);
        OnBossSpawn?.Invoke();

        // 지원 적 스폰
        foreach(EnemySpawnInfo spawnInfo in bossWave.supportEnemies)
        {
            float elapsedTime = Time.time - waveStartTime;
            float waitTime = spawnInfo.spawnTime - elapsedTime;

            if(waitTime > 0)
            {
                yield return new WaitForSeconds(waitTime);
            }

            SpawnEnemy(spawnInfo);
        }

        isSpawningWave = false;

        // 보스가 처치될 때까지 대기
        while(activeBoss != null)
        {
            yield return new WaitForSeconds(0.5f);
        }

        OnBossDefeeated?.Invoke();
        bossFightActive = false;

        // 지원 적 처리 대기
        while (activeEnemies.Count > 0)
        {
            yield return new WaitForSeconds(0.5f);
        }

        CompleteWave(bossWave);
    }

    /// <summary>
    /// 일반 적 스폰
    /// </summary>
    private void SpawnEnemy(EnemySpawnInfo spawnInfo)
    {
        if(spawnInfo.enemyStats == null || spawnInfo.enemyStats.prefab == null)
        {
            Debug.LogWarning("Invalid enemy spawn info");
            return;
        }

        // 스폰 위치 결정
        SpawnPoint spawnPoint = GetSpawnPoint(spawnInfo);
        if (spawnPoint == null || spawnPoint.transform == null)
        {
            Debug.LogError("No valid spawn point available");
            return;
        }

        //적 생성
        GameObject enemy = Instantiate(
            spawnInfo.enemyStats.prefab,
            spawnPoint.transform.position,
            Quaternion.identity
            );

        //능력치 적용
        ApplyEnemyStats(enemy, spawnInfo.enemyStats);

        //사망 시 보상 설정
        SetupEnemyRewards(enemy, spawnInfo.enemyStats);

        //이동 대기 설정
        if(spawnInfo.waitBeforeMove > 0)
        {
            StartCoroutine(DelayEnemyMovement(enemy, spawnInfo.waitBeforeMove));
        }

        // 정지 지점 설정
        if (spawnInfo.pausePoints.Count > 0)
        {
            SetupPausePoints(enemy, spawnInfo);
        }

        activeEnemies.Add(enemy);

        Debug.Log($"Spawned {spawnInfo.enemyStats.enemyName} at {spawnPoint.transform.position}");
    }

    /// <summary>
    /// 스폰 포인트 가져오기
    /// </summary>
    private SpawnPoint GetSpawnPoint(EnemySpawnInfo spawnInfo)
    {
        if(spawnPointManager == null)
        {
            Debug.LogError("SpawnPointManager not found!");
            return null;
        }

        //적 타입에 따라 스폰 포인트 선택
        if(spawnInfo.enemyStats.isFlying)
        {
            return spawnPointManager.GetSpawnPointByType(SpawnPointType.Air);
        }
        else if(spawnInfo.enemyStats.isBoss)
        {
            return spawnPointManager.GetSpawnPointByType(SpawnPointType.Boss);
        }
        else
        {
            //인덱스가 지정되어 있으면 해당 포인트 사용
            if(spawnInfo.spawnPointIndex >= 0)
            {
                return spawnPointManager.GetSpawnPoint(spawnInfo.spawnPointIndex);
            }
            //아니면 랜덤
            return spawnPointManager.GetRandomSpawnPoint();
        }
    }
    /// <summary>
    /// 적 사망 시 보상 결정
    /// </summary>
    private void SetupEnemyRewards(GameObject enemy, EnemyStats stats)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if(health != null)
        {
            health.OnDeath += () => GiveEnemyRewards(stats);
        }
    }

    /// <summary>
    /// 보스 스폰
    /// </summary>
    private void SpawnBoss(BossStats bossStats)
    {
        //보스 전용 스폰 포인트 가져오기
        SpawnPoint bossSpawnPoint = null;
        if(spawnPointManager != null)
        {
            bossSpawnPoint = spawnPointManager.GetSpawnPointByType(SpawnPointType.Boss);
        }

        if (bossStats == null || bossStats.prefab == null)
        {
            Debug.LogError("Invalid boss stats");
            return;
        }

        //보스 스폰 포인트가 없으면 기본 스폰 포인트 사용
        if(bossSpawnPoint == null || bossSpawnPoint.transform == null)
        {
            if(spawnPointManager != null)
            {
                bossSpawnPoint = spawnPointManager.GetSpawnPoint(0);
            }
        }

        // 스폰 포인트가 여전히 없으면 에러
        if(bossSpawnPoint == null || bossSpawnPoint.transform == null)
        {
            Debug.LogError("No valid spawn point for boss!");
            return;
        }

        GameObject bossObj = Instantiate(
            bossStats.prefab,
            bossSpawnPoint.transform.position,
            Quaternion.identity
            );

        activeBoss = bossObj.GetComponent<BossController>();
        if (activeBoss == null)
        {
            activeBoss = bossObj.AddComponent<BossController>();
        }
        // 보스 초기화는 BossController에서 처리

        Debug.Log($"Boss {bossStats.bossName} spawned!");
    }

    /// <summary>
    /// 적 처치 보상 지급
    /// </summary>
    private void GiveEnemyRewards(EnemyStats stats)
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.AddPoint(stats.pointReward);
        }
    }

    /// <summary>
    /// 적 능력치 적용
    /// </summary>
    private void ApplyEnemyStats(GameObject enemy, EnemyStats stats)
    {
        // EnemyAdvanced 컴포넌트
        EnemyAdvanced enemyScript = enemy.GetComponent<EnemyAdvanced>();
        if(enemyScript != null)
        {
            enemyScript.SetEnemyStats(stats);

            enemyScript.SetMovementType(stats.movementType);

            //리플렉션으로 moveSpeed 설정
            var field = enemyScript.GetType().GetField("moveSpeed",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            if(field != null)
            {
                float adjustedSpeed = stats.moveSpeed * currentStageData.speedMultiplier;
                field.SetValue(enemyScript, adjustedSpeed);
            }
        }

        // EnemyHealth 컴포넌트
        EnemyHealth healthScript = enemy.GetComponent<EnemyHealth>();
        if(healthScript != null)
        {
            int adjustedHealth = Mathf.RoundToInt(stats.maxHealth * currentStageData.healthMultiplier);
            healthScript.SetMaxHealth(adjustedHealth);
        }

        // EnemyTargetAi 컴포넌트
        if(stats.canAttackTowers)
        {
            EnemyTargetingAI targetingAI = enemy.GetComponent<EnemyTargetingAI>();
            if(targetingAI == null)
            {
                targetingAI = enemy.AddComponent<EnemyTargetingAI>();
            }

            //공격력 조정
            int adjustedDamage = Mathf.RoundToInt(stats.attackDamage * currentStageData.damaageMultiplier);
        }

        // 스케일 적용
        enemy.transform.localScale = Vector3.one * stats.scale;

        //색상 적용
        Renderer renderer = enemy.GetComponentInChildren<Renderer>();
        if(renderer != null)
        {
            renderer.material.color = stats.tintColor;
        }
    }

    /// <summary>
    /// 이동 지연
    /// </summary>
    private IEnumerator DelayEnemyMovement(GameObject enemy, float delay)
    {
        EnemyAdvanced enemyScript = enemy.GetComponent<EnemyAdvanced>();
        if (enemyScript != null)
        {
            //TODO: 이동 멈춤
        }

        yield return new WaitForSeconds(delay);

        if (enemyScript != null)
        {
            //TODO: 이동 재개
        }
    }

    /// <summary>
    /// 정지 지점 설정
    /// </summary>
    private void SetupPausePoints(GameObject enemy, EnemySpawnInfo spawnInfo)
    {
        //TODO: 정지 지점 컴포넌트 추가
    }

    /// <summary>
    /// 웨이브 완료
    /// </summary>
    private void CompleteWave(WaveData wave)
    {
        Debug.Log($"Wave {wave.waveNumber} completed!");
        OnWavecomplete?.Invoke(wave.waveNumber);

        // 클리어 보너스 지급
        if(GameManager.Instance != null)
        {
            GameManager.Instance.AddPoint(wave.bonusPoint);
        }
        
        // 다음 웨이브 자동 시작
        if(currentWaveIndex < currentStageData.TotalWaves)
        {
            StartCoroutine(DelayNextWave(wave.nextWaveDelay));
        }
        else
        {
            CompleteStage();
        }
    }

    /// <summary>
    /// 다음 웨이브 지연
    /// </summary>
    private IEnumerator DelayNextWave(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartNextWave();
    }

    /// <summary>
    /// 스테이지 완료
    /// </summary>
    private void CompleteStage()
    {
        if (stageCompleted) return;

        stageCompleted = true;

        Debug.Log($"Stage {currentStageData.stageName} completed!");
        OnStageComplete?.Invoke();

        if(GameManager.Instance != null)
        {
            //TODO: 보상 추가
        }
    }

    /// <summary>
    /// 스테이지 실패
    /// </summary>
    public void FailStage()
    {
        Debug.Log($"Stage {currentStageData.stageName} failed");
        OnStageFailed?.Invoke();
    }

    /// <summary>
    /// 스테이지 데이터 변경
    /// </summary>
    public void LoadStage(StageData newStageData)
    {
        currentStageData = newStageData;
        currentWaveIndex = 0;
        stageCompleted = false;
        bossFightActive = false;

        foreach(GameObject enemy in activeEnemies)
        {
            if(enemy != null) Destroy(enemy);
        }
        activeEnemies.Clear();

        if(activeBoss != null)
        {
            Destroy(activeBoss.gameObject);
            activeBoss = null;
        }

        InitailizeStage();
    }

    // Getter
    public StageData CurrentStage => currentStageData;
    public int CurrentWaveNumber => currentWaveIndex;
    public int TotalWaves => currentStageData?.TotalWaves ?? 0;
    public bool IsSpawning => isSpawningWave;
    public bool IsBossFight => bossFightActive;
    public int ActiveEnemyCount => activeEnemies.Count;
}