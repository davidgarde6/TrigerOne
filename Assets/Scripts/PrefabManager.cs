using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabManager : MonoBehaviour
{
    public static PrefabManager Instance;
    [SerializeField] private GameObject[] playerPrefabs;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(this);
        }
    }

    public GameObject GetPlayerPrefab(int playerIndex)
    {
        return playerPrefabs[playerIndex];
    }
}
