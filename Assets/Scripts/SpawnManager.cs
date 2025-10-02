using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    private float coolDown = 5f;

    private string activeFaction = "Crows";
    [SerializeField] private GameObject[] rabbitFaction;
    [SerializeField] private GameObject[] crowFaction;
    [SerializeField] private Transform spawnPoint;

    void Update()
    {
        if(coolDown <= 0)
        {
            SpawnEnemy();
            coolDown = 5f;
        }
        else
        {
            coolDown -= Time.deltaTime;
        }
    }

    public void SpawnEnemy()
    {
        int randomEnemy = 0;

        switch (activeFaction)
        {
            case "Crows":
                randomEnemy = Random.Range(0, crowFaction.Length);
                Instantiate(crowFaction[randomEnemy], new Vector2(spawnPoint.position.x, spawnPoint.position.y), crowFaction[randomEnemy].transform.rotation);
                break;
            case "Rabbits":
                randomEnemy = Random.Range(0, rabbitFaction.Length);
                Instantiate(rabbitFaction[randomEnemy], new Vector2(spawnPoint.position.x, spawnPoint.position.y), rabbitFaction[randomEnemy].transform.rotation);
                break;
        }
    }
}
