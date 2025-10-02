using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShipBehaviour : MonoBehaviour
{
    public bool goingLeft = true;
    public bool hurt = false;
    public float hurtCooldown = 1f;
    public float movementSpeed;
    private float health;
    [SerializeField] private float maxHealth;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private GameObject healthBar;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if (hurt)
        {
            hurtCooldown -= Time.fixedDeltaTime;

            if (hurtCooldown <= 0f)
            {
                hurt = false;
                hurtCooldown = 1f;
                healthBar.SetActive(false);
            }
        }
        else
        {
            float moveDirection = goingLeft ? -1f : 1f;
            rb.velocity = new Vector2(moveDirection * movementSpeed, rb.velocity.y);
            if (goingLeft)
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
            else
            {
                Vector3 scale = transform.localScale;
                scale.x = -Mathf.Abs(scale.x);
                transform.localScale = scale;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "ToRight")
        {
            goingLeft = false;
        }
        else if (other.gameObject.tag == "ToLeft")
        {
            goingLeft = true;
        }
    }

    public void DeployMissile()
    {
        Instantiate(missilePrefab, new Vector2(transform.position.x, transform.position.y), missilePrefab.transform.rotation);
    }

    public void TakeDamage(float damage)
    {
        if (hurt) return;
        healthBar.SetActive(true);
        health -= damage;
        animator.Play("Damage");
        hurt = true;

        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        healthBar.transform.GetChild(0).transform.GetChild(0).GetComponent<Image>().fillAmount = health / maxHealth;
        if (health <= 0)
        {
            DestroyEnemy();
        }
    }

    public void DestroyEnemy()
    {
        Destroy(this.gameObject);
    }
}
