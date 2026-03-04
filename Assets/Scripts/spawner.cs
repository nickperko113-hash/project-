using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    private void Start()
    {

    }

    public GameObject SpawnEnemy()
    {
        GameObject newEmemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        return newEmemy;
    }
}
