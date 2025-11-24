using UnityEngine;

public class S_EnemySpawner : MonoBehaviour
{
    [Header("Paramètres de Spawn")]
    public GameObject EnemyPrefab;
    public float SpawnInterval = 5f;
    public int MaxEnemies = 20;

    [Header("Zone de Spawn")]
    public Transform SpawnPoint; // Tu places ici ton point dans l'inspecteur

    [Header("Cible des ennemis")]
    public string TargetBuildingTag = "Base"; // Le tag du bâtiment à attaquer

    private S_Building mainTarget;
    private int currentEnemies = 0;

    private void Start()
    {
        // Trouver la cible au début
        GameObject targetObj = GameObject.FindGameObjectWithTag(TargetBuildingTag);
        if (targetObj != null)
        {
            mainTarget = targetObj.GetComponent<S_Building>();
        }
        else
        {
            Debug.LogWarning($"⚠️ Aucun bâtiment trouvé avec le tag \"{TargetBuildingTag}\" !");
        }

        InvokeRepeating(nameof(SpawnEnemy), 0f, SpawnInterval);
    }

    private void SpawnEnemy()
    {
        if (currentEnemies >= MaxEnemies) return;
        if (EnemyPrefab == null) return;

        Vector3 spawnPosition = (SpawnPoint != null) ? SpawnPoint.position : transform.position;

        GameObject newEnemy = Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity);

        // ---- Assigner la cible à l’ennemi ----
        S_Enemy enemyAI = newEnemy.GetComponent<S_Enemy>();
        if (enemyAI != null)
        {
            enemyAI.MainTarget = mainTarget;
            enemyAI.OnEnemyDeath += OnEnemyDeath;
        }

        currentEnemies++;
    }

    private void OnEnemyDeath()
    {
        currentEnemies--;
    }
}
