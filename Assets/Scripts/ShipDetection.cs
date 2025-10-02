using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipDetection : MonoBehaviour
{
    [SerializeField] private ShipBehaviour ship;
    private float missileCooldown;

    void Update()
    {
        if(missileCooldown > 0f)
        {
            missileCooldown -= Time.deltaTime;
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            if(missileCooldown <= 0)
            {
                ship.DeployMissile();
                missileCooldown = 4f;
            }
        }
    }
}
