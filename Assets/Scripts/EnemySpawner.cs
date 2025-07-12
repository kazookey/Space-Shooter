using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int rows = 3, columns = 6;
    public float spacing = 1.5f;
    public float respawnDelay = 2f;

    private GameObject[,] enemyGrid;

    void Start()
    {
        SpawnEnemies();
    }

    void Update()
    {
        if (AllEnemiesCleared())
        {
            StartCoroutine(RespawnAfterDelay());
        }
    }

    void SpawnEnemies()
    {
        enemyGrid = new GameObject[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector3 pos = transform.position + new Vector3(col * spacing, -row * spacing, 0);
                GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);

                enemyGrid[row, col] = enemy;
            }
        }
    }

    bool AllEnemiesCleared()
    {
        foreach (GameObject enemy in enemyGrid)
        {
            if (enemy != null)
                return false;
        }
        return true;
    }

    IEnumerator RespawnAfterDelay()
    {
        enabled = false;

        yield return new WaitForSeconds(respawnDelay);
        SpawnEnemies();

        enabled = true;
    }
}
