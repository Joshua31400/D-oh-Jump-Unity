using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Prefabs — Plateformes")]
    public GameObject normalPlatformPrefab;
    public GameObject breakablePlatformPrefab;
    public GameObject movingPlatformPrefab;

    [Header("Prefab — Ennemi")]
    public GameObject enemyPrefab;
    public GameObject shooterEnemyPrefab;

    [Header("Power-ups")]
    public GameObject springPrefab;

    [Header("Références")]
    public Transform player;

    [Header("Level Settings")]
    public float levelWidth = 4.5f;
    public int   initialPlatformCount = 12;

    [Header("Difficulty curve")]
    [Tooltip("The difficulty reaches its maximum at this height (in Unity units).")]
    public float maxDifficultyHeight = 100f;
    [Tooltip("Enemies and mobile platforms only appear from this height.")]
    public float dangerZoneHeight = 15f;

    // Intern state
    private float spawnY = 3f;
    private bool  lastWasBreakable = false;

    //  Difficulty curve: float 0 (start) → 1 (maximum)
    private float Difficulty => Mathf.Clamp01(spawnY / maxDifficultyHeight);

    // The vertical distance between two platforms increases with the difficulty.
    // After a break: the distance is reduced — the upper platform must remain
    // The following algorithm was taken on stack overflow and adapted on the project
    private float CalculateGap()
    {
        if (lastWasBreakable)
            return Random.Range(1.2f, 1.8f);

        float minGap = Mathf.Lerp(1.5f, 2.8f, Difficulty);
        float maxGap = Mathf.Lerp(2.5f, 4.0f, Difficulty);
        return Random.Range(minGap, maxGap);
    }

    // Select plateform type with high score
    private GameObject SelectPrefab()
    {
        float breakableChance = Mathf.Lerp(0f, 0.30f, Difficulty);
        float movingChance    = Mathf.Lerp(0f, 0.20f, Mathf.Clamp01((spawnY - dangerZoneHeight) / 60f));

        // Never two consecutive breakages
        if (lastWasBreakable) breakableChance = 0f;

        float roll = Random.value;

        if (roll < breakableChance && breakablePlatformPrefab != null)
            return breakablePlatformPrefab;

        if (roll < breakableChance + movingChance && movingPlatformPrefab != null)
            return movingPlatformPrefab;

        return normalPlatformPrefab;
    }

    private void Start()
    {
        for (int i = 0; i < initialPlatformCount; i++)
            SpawnPlatform();
    }

    private void Update()
    {
        if (player != null && player.position.y + 15f > spawnY)
            SpawnPlatform();
    }

    private void SpawnPlatform()
    {
        Vector3 pos = new Vector3(
            Random.Range(-levelWidth, levelWidth),
            spawnY + CalculateGap(),
            0f
        );

        var spawned = Instantiate(SelectPrefab(), pos, Quaternion.identity);

        lastWasBreakable = spawned.GetComponent<BreakablePlatformBehaviour>() != null;

        TrySpawnEnemy(pos);
        
        // Try to make spawn spring
        TrySpawnSpring(spawned, pos); 

        spawnY = pos.y;
    }

    private void TrySpawnEnemy(Vector3 platformPos)
    {
        if (enemyPrefab == null || platformPos.y <= dangerZoneHeight) return;

        // Lowering the maximum frequency (from 25% to 8%)
        float chance = Mathf.Lerp(0f, 0.08f, Mathf.Clamp01((platformPos.y - dangerZoneHeight) / 80f));

        if (Random.value < chance)
        {
            // (50/50) to choose which enemy will appear
            GameObject enemyToSpawn;
            if (shooterEnemyPrefab != null && Random.value > 0.5f)
            {
                enemyToSpawn = shooterEnemyPrefab;
            }
            else
            {
                enemyToSpawn = enemyPrefab;
            }
            
            Instantiate(enemyToSpawn, new Vector3(platformPos.x, platformPos.y + 2f, 0f), Quaternion.identity);
        }
    }

    private void TrySpawnSpring(GameObject platform, Vector3 platformPos)
    {
        // Can't put a spring on a brittle platform
        if (springPrefab == null || lastWasBreakable) return;

        // 5% chance of getting a spring
        if (Random.value < 0.05f) 
        {
            Vector3 springPos = new Vector3(platformPos.x, platformPos.y + 0.6f, 0f);
            GameObject spring = Instantiate(springPrefab, springPos, Quaternion.identity);
            
            // Tell the spring to be the "child" of the platform
            // Thus, if the platform is a "Moving Platform", the spring will move with it
            spring.transform.SetParent(platform.transform);
        }
    }
}