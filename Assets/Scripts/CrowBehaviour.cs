using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrowBehaviour : EnemyBehaviour
{
    public Animator gunAnimator;
    private bool shooting = false;
    private bool canShoot = true;
    private float shootCooldown;
    private float shootingTime;
    void Update()
    {
        if (shooting)
        {
            Debug.Log("DISPARANDO");
            if(shootingTime <= 3f)
            {
                shootingTime += Time.deltaTime;
            }
            else
            {
                Debug.Log("PARA DE DISPARAR");
                StopShooting();
            }
        }
        else
        {
            if (shootCooldown > 0)
            {
                Debug.Log("REDUCIENDO COOLDOWN");
                shootCooldown -= Time.deltaTime;
                canShoot = false;
            }
            else
            {
                Debug.Log("VUELVE A PODER DISPARAR");
                canShoot = true;
            }
        }
    }

    public void StartShooting()
    {
        Debug.Log("COMIENZA A DISPARAR");
        shooting = true;
        gunAnimator.Play("Shoot");
        animator.Play("Idle");
    }

    public void StopShooting()
    {
        shooting = false;
        canShoot = true;
        shootingTime = 0f;
        shootCooldown = 3f;
        gunAnimator.Play("Idle");
        animator.Play("Walk");
    }
    protected override void EnemyAction()
    {
        if (shooting)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }
        float distanceX = targetedPlayer.transform.position.x - transform.position.x;
        if (Mathf.Abs(distanceX) > 0.1f)
        {
            rb.velocity = new Vector2(Mathf.Sign(distanceX) * movementSpeed, rb.velocity.y);
            if(distanceX > 0)
            {
                Vector3 scale = transform.localScale;
                scale.x = -Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
            else
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
    }

    public bool GetCanShoot()
    {
        return canShoot;
    }
}
