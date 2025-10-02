using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunCollision : MonoBehaviour
{
    [SerializeField] private CrowBehaviour crow;
    [SerializeField] private float damage;

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
            if (crow.GetCanShoot())
            {
                crow.StartShooting();
                other.gameObject.GetComponent<PlayerController>().TakeDamage(damage);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            crow.StopShooting();
        }
    }
}
