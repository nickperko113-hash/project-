using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public List<GameObject> spawnerList = new List<GameObject>();
    public List<GameObject> enemyList = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] spawners = GameObject.FindGameObjectsWithTag("Spawner");

        for(int i = 0; i < spawners.Length; i++)
        {
            spawnerList.Add(spawners[i]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            SpawnRandom();
        }
    }

    public void SpawnRandom()
    {
        int randNumber = Random.Range(0, spawnerList.Count);

        GameObject newEnemy = spawnerList[randNumber].GetComponent<spawner>().SpawnEnemy();
        enemyList.Add(newEnemy);
        newEnemy.gameObject.GetComponent<Enemy>().spawnManager = this;
    }

    public void SpawnAll()
    {
        for (int i = 0; i < spawnerList.Count; i++)
        {
        GameObject newEnemy = spawnerList[i].GetComponent<spawner>().SpawnEnemy();
        enemyList.Add(newEnemy);
        newEnemy.gameObject.GetComponent<Enemy>().spawnManager = this;
        }
    }

    public void RemoveEnemy(GameObject enemyToRemove)
    {
        enemyList.Remove(enemyToRemove);

        if(enemyList.Count < 1)
        {
            SpawnAll();
        }
    }

}
