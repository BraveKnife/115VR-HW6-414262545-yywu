using System.Collections;
using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    [Header("掉落物 Prefab")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("難度與生成參數")]
    [Tooltip("每隔幾秒產生一顆物品")]
    public float interval = 1.2f;

    [Tooltip("物品往下掉落的速度")]
    public float speed = 4f;

    [Range(0f, 1f)]
    [Tooltip("產生炸彈的機率（0.3 代表 30%）")]
    public float bombRate = 0.3f;

    [Header("生成位置範圍（九宮格上方）")]
    public float minX = -1.2f;
    public float maxX = 1.2f;
    public float minZ = -1.2f;
    public float maxZ = 1.2f;
    public float spawnY = 4.5f;

    private bool isSpawning = true;
    private Coroutine spawnRoutine;

    void Start()
    {
        StartSpawning();
    }

    public void StartSpawning()
    {
        isSpawning = true;
        if (spawnRoutine == null)
        {
            spawnRoutine = StartCoroutine(SpawnLoop());
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    IEnumerator SpawnLoop()
    {
        while (isSpawning)
        {
            SpawnItem();
            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnItem()
    {
        if (applePrefab == null || bombPrefab == null) return;

        // 依照 bombRate 決定要生 Bomb 還是 Apple
        bool spawnBomb = Random.value < bombRate;
        GameObject prefabToSpawn = spawnBomb ? bombPrefab : applePrefab;

        // 在九宮格上方隨機挑一個位置
        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);
        Vector3 spawnPos = new Vector3(randomX, spawnY, randomZ);

        GameObject spawnedObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        // 套用 Factory 設定的掉落速度
        FallingItem falling = spawnedObj.GetComponent<FallingItem>();
        if (falling != null)
        {
            falling.fallSpeed = speed;
        }
    }
}