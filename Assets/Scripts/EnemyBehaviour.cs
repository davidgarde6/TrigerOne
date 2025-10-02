using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBehaviour : MonoBehaviour
{
    public GameObject platform;
    public GameObject targetedPlayer;

    private bool goingLeft = true;
    private bool goingDown = true;
    public bool patrolling = true;
    public bool onAir = true;
    public int movementSpeed;
    private float health;
    private bool hurt;
    private float hurtCooldown = 1f;
    private float jumpCooldown = 0f;
    [SerializeField] float maxHealth;

    public List<GameObject> entitiesInRange = new List<GameObject>();

    public Rigidbody2D rb;
    public SpriteRenderer sprite;
    [SerializeField] private GameObject healthBar;
    public Animator animator;

    void Start()
    {
        health = maxHealth;
    }

    void FixedUpdate()
    {
        if (jumpCooldown > 0f)
        {
            jumpCooldown -= Time.fixedDeltaTime;
            return;
        }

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
            if (patrolling)
            {
                Debug.Log("PATRULLANDO");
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
            else
            {
                if (targetedPlayer == null) return;

                if (InSamePlatform(targetedPlayer.GetComponent<PlayerController>().platform, platform))
                {
                    EnemyAction();
                }
                else
                {
                    if (jumpCooldown > 0f || platform == null) return;
                    Debug.Log("DISTINTA PLATAFORMA");
                    PlatformInfo platformInfo = platform.GetComponent<PlatformInfo>();
                    JumpingPoint destination = null;

                    if (targetedPlayer.transform.position.y < transform.position.y)
                    {
                        Debug.Log("BAJANDO");
                        destination = platformInfo.downwardsJumpingPoint;
                        goingDown = true;
                    }
                    else
                    {
                        Debug.Log("SUBIENDO");
                        destination = platformInfo.upwardsJumpingPoint;
                        goingDown = false;
                    }

                    if (destination != null)
                    {

                        float distanceX = destination.transform.position.x - transform.position.x;
                        if (Mathf.Abs(distanceX) > 0.1f)
                        {
                            rb.velocity = new Vector2(Mathf.Sign(distanceX) * movementSpeed, rb.velocity.y);
                            if (distanceX > 0)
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
                            goingLeft = distanceX < 0;
                        }
                        else
                        {
                            rb.velocity = new Vector2(0, rb.velocity.y); // detenerse cuando llega
                        }
                    }
                }
            }
        }
    }

    protected virtual void EnemyAction()
    {
        Debug.Log("MISMA PLATAFORMA");
        float distanceX = targetedPlayer.transform.position.x - transform.position.x;
        if (Mathf.Abs(distanceX) > 0.1f)
        {
            rb.velocity = new Vector2(Mathf.Sign(distanceX) * movementSpeed, rb.velocity.y);
            if (distanceX > 0)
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

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Suelo")
        {
            platform = other.gameObject;
            onAir = false;
        }
        if (other.gameObject.tag == "ToRight")
        {
            goingLeft = false;
        }
        else if (other.gameObject.tag == "ToLeft")
        {
            goingLeft = true;
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.tag == "Suelo")
        {
            platform = null;
            onAir = true;
        }
    }

    public void ApplyForce(float verticalForce, float horizontalForce, float cooldown)
    {
        Vector2 jumpForce = new Vector2(horizontalForce, verticalForce);
        rb.AddForce(jumpForce, ForceMode2D.Impulse);
        jumpCooldown = cooldown;
    }

    public void AddEntity(GameObject entity)
    {
        if (entitiesInRange.Contains(entity)) return;
        entitiesInRange.Add(entity);

        if (entity.tag == "Player" && targetedPlayer == null)
        {
            targetedPlayer = entity;
            ChangeBehaviour(false);
        }
    }

    public void RemoveEntity(GameObject entity)
    {
        entitiesInRange.Remove(entity);

        foreach (GameObject creature in entitiesInRange)
        {
            if (creature.gameObject.tag == "Player")
            {
                targetedPlayer = creature;
                ChangeBehaviour(false);
                return;
            }
        }
        targetedPlayer = null;
        ChangeBehaviour(true);
    }

    public void ChangeBehaviour(bool isPatrolling)
    {
        patrolling = isPatrolling;
    }

    private bool InSamePlatform(GameObject playerPlatform, GameObject enemyPlatform)
    {
        return playerPlatform == enemyPlatform;
    }

    public void TakeDamage(float damage)
    {
        if (hurt) return;
        healthBar.SetActive(true);
        health -= damage;
        animator.Play("Damage");
        hurt = true;

        if (targetedPlayer != null)
        {
            Vector2 direction = (transform.position - targetedPlayer.transform.position).normalized;
            direction.y = 0;
            rb.AddForce(direction * 250f, ForceMode2D.Impulse);
        }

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

    public bool GetGoingDown()
    {
        return goingDown;
    }

    public bool GetGoingLeft()
    {
        return goingLeft;
    }

    public bool CanJump()
    {
        return jumpCooldown <= 0f;
    }

    public bool GetFlippedSprite()
    {
        Vector3 scale = transform.localScale;
        return scale.x < 0;
    }

    public void FlipSprite()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1; // cambia de positivo a negativo o al revés
        transform.localScale = scale;

        goingLeft = scale.x < 0;
    }

    public void StopForces()
    {
        rb.velocity = new Vector2(0f, rb.velocity.y);
    }
}
