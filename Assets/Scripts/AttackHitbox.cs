using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] PlayerController player;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            other.gameObject.GetComponent<EnemyBehaviour>().TakeDamage(player.damage);
        }
        else if(other.gameObject.tag == "Ship")
        {
            other.gameObject.GetComponent<ShipBehaviour>().TakeDamage(player.damage);
        }
    }
}
