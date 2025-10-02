using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpingPoint : MonoBehaviour
{
    public string verticalDirection;   // "Up" o "Down"
    public string horizontalDirection; // "Left" o "Right"
    public float verticalForce;
    public float horizontalForce;
    public float cooldown;
    private float jumpCooldown;

    void Update()
    {
        if(jumpCooldown > 0f)
        {
            jumpCooldown -= Time.deltaTime;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (jumpCooldown > 0f) return;
        if (other.gameObject.tag == "Enemy")
        {
            EnemyBehaviour behaviour = other.gameObject.GetComponent<EnemyBehaviour>();

            if (behaviour.CanJump())
            {
                if (behaviour.GetFlippedSprite() && horizontalDirection == "Left")
                {
                    if (!behaviour.patrolling)
                    {
                        behaviour.FlipSprite();
                    }
                    behaviour.StopForces();
                }else if(!behaviour.GetFlippedSprite() && horizontalDirection == "Right")
                {
                    if (!behaviour.patrolling)
                    {
                        behaviour.FlipSprite();
                    }
                    behaviour.StopForces();
                }
                else
                {
                    behaviour.StopForces();
                }

                bool correctHorizontal =
                    (horizontalDirection == "Left" && behaviour.GetGoingLeft()) ||
                    (horizontalDirection == "Right" && !behaviour.GetGoingLeft());

                if (behaviour.GetGoingDown() && verticalDirection == "Down" && correctHorizontal && !behaviour.onAir)
                {
                    behaviour.ApplyForce(verticalForce, horizontalForce, cooldown);
                    jumpCooldown = 0.5f;
                }
                else if (!behaviour.GetGoingDown() && verticalDirection == "Up" && correctHorizontal && !behaviour.onAir)
                {
                    behaviour.ApplyForce(verticalForce, horizontalForce, cooldown);
                    jumpCooldown = 0.5f;
                }
            }
        }
    }
}
