using UnityEngine;

public class SpawnManager4 : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject powerupPrefab;

    private float spawnRange = 9f;

    public int enemyCount;
    public int waveNumber = 1;

    void Start()
    {
        // 첫 번째 웨이브 시작
        Instantiate(powerupPrefab, GenerateSpawnPosition(),
            powerupPrefab.transform.rotation);

        SpawnEnemyWave(waveNumber);
    }

    void Update()
    {
        // 현재 남아 있는 적의 수 확인
        enemyCount = FindObjectsByType<Enemy>(
            FindObjectsSortMode.None
        ).Length;

        // 모든 적이 제거되면 다음 웨이브 시작
        if (enemyCount == 0)
        {
            waveNumber++;

            // 파워업 생성
            Instantiate(powerupPrefab, GenerateSpawnPosition(),
                powerupPrefab.transform.rotation);

            // 새로운 웨이브 생성
            SpawnEnemyWave(waveNumber);
        }
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        // 지정된 수만큼 적 생성
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(),
                enemyPrefab.transform.rotation);
        }
    }

    private Vector3 GenerateSpawnPosition()
    {
        // 무작위 생성 위치 계산
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);

        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);

        return randomPos;
    }
}