using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public GameObject player;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 currentPosition = transform.position;

        if (player.transform.position.x > 0 && player.transform.position.x < 28)
        {
            currentPosition.x = player.transform.position.x;
        }
        else if(player.transform.position.x < 0)
        {
            currentPosition.x = 0;
        }else if(player.transform.position.x > 28)
        {
            currentPosition.x = 28;
        }

        if (player.transform.position.y > 0)
        {
            currentPosition.y = player.transform.position.y;
        }
        else
        {
            currentPosition.y = 0;
        }

        transform.position = currentPosition;
    }
}
