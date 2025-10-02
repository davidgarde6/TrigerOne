using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaController : MonoBehaviour
{
    [SerializeField] private EnemyBehaviour enemy;

    void OnTriggerStay2D(Collider2D other)
    {
        enemy.AddEntity(other.gameObject);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        enemy.RemoveEntity(other.gameObject);
    }
}
