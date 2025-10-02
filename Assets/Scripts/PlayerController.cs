using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public GameObject platform;

    private float movementSpeed = 5f;
    private Vector2 inputMovement;
    private float jumpForce = 500f;
    public float damage;
    public float health;
    public float maxHealth;

    private float attackCooldown = 1f;

    private bool canJump = true;
    private bool canAttack = true;
    private bool canMove = true;
    private bool onTheFloor = true;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject hitbox;
    
    void Update()
    {
        if(attackCooldown <= 0 && !canAttack)
        {
            attackCooldown = 1f;
            canAttack = true;
        }
        else
        {
            attackCooldown -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if(rb.velocity.y == 0 && onTheFloor)
        {
            canJump = true;
        }
        else
        {
            canJump = false;
        }

        if (!canMove) return;
        rb.velocity = new Vector2(inputMovement.x * movementSpeed, rb.velocity.y);

        if (inputMovement.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Jump") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Attack2") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Damage"))
            {
                animator.Play("Walk");
                hitbox.SetActive(false);
            }
        }
        else if (inputMovement.x > 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Jump") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Attack2") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Damage"))
            {
                animator.Play("Walk");
                hitbox.SetActive(false);
            }
        }
        else if (inputMovement.x == 0 && inputMovement.y == 0)
        {
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Attack") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Jump") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Attack2") && !animator.GetCurrentAnimatorStateInfo(0).IsName("Damage"))
            {
                animator.Play("Idle");
                hitbox.SetActive(false);
            }
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        inputMovement = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!canJump) return;
        animator.Play("Jump");
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        canJump = false;
    }

    public void OnShield(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            animator.Play("Shield");
            canMove = false;
            canJump = false;
            rb.velocity = new Vector2(0, rb.velocity.y);
        }

        if (context.canceled)
        {
            animator.Play("Idle");
            canMove = true;
            canJump = true;
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Debug.Log("INTERACTUA");
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        Debug.Log("CORRE");
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!canAttack) return;
        animator.Play("Attack");
        hitbox.SetActive(true);
        canAttack = false;
    }

    public void OnSpecialAttack(InputAction.CallbackContext context)
    {
        if (context.performed && canAttack)
        {
            animator.Play("Attack2");
            canAttack = false;
        }
        else
        {
            animator.Play("Idle");
        }
    }

    public void OnSummon(InputAction.CallbackContext context)
    {
        Debug.Log("INVOCA");
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Suelo")
        {
            animator.Play("Landing");
            onTheFloor = true;
            platform = other.gameObject;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Suelo"))
        {
            onTheFloor = false;
        }
    }

    public void TakeDamage(float damageToTake)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Shield") || animator.GetCurrentAnimatorStateInfo(0).IsName("Damage")) return;
        animator.Play("Damage");
        health -= damageToTake;

        UIManager.Instance.UpdatePlayerHealthBar(health, maxHealth);

        if(health <= 0)
        {
            Destroy(this.gameObject);
            UIManager.Instance.ShowGameOverScreen();
        }
    }
}
