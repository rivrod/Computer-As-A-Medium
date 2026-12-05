using UnityEngine;

public class SafeSpace : MonoBehaviour
{
    public SpawnEnemy enemySpawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Stop new enemies from spawning
            if (enemySpawner != null)
            {
                enemySpawner.isSpawning = false;
                enemySpawner.StopCoroutine("SpawnEnemyNow");
            }

            // Destroy all enemies currently in the scene
            GameObject[] activeEnemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemy in activeEnemies)
            {
                Destroy(enemy);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && enemySpawner != null)
        {
            // Resume spawning when Fluttershy leaves SafeSpace
            if (!enemySpawner.isSpawning)
            {
                enemySpawner.isSpawning = true;
                enemySpawner.StartCoroutine("SpawnEnemyNow");
            }
        }
    }
}
