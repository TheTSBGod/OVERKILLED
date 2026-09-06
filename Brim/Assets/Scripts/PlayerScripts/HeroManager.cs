using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class HeroManager : MonoBehaviour
{
    public GameObject attackHitbox;
    public ParticleSystem attackEffect;
    [Header("Physics")]
    [SerializeField]
    //private bool wallCling;
    public bool isClinging;
    public int facingDirection = 1;
    public float HERO_GRAVITY;
    public float moveSpeed;
    public float jumpForce;
    public GameObject groundChecker;
    public int wsg;


    [Header("AttackStats")]
    public float ATTACK_DAMAGE;
    public float AttackFrames;
    public float AttackCooldown;

    [Header("AbilityStats")]
    public bool CanDash;
    public float DASH_SPEED;
    public float DASH_TIME;
    public float DASH_COOLDOWN;
    //public bool CanMissle;
    //public int MISSLE_DAMAGE;
    //public int MISSLE_COST;

    [Header("FuelStats")]
    public int MAX_FUEL;
    public float fuel;

    public float PlayerHealth;

    [SerializeField]
    private LayerMask groundLayer;
    private bool CanDoubleJump;
    public bool isJumping;
    private bool isDashing;
    private Rigidbody2D rb;
    private InputAction move;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        move = InputSystem.actions.FindAction("Move");
    }
    private bool isGrounded()
    {
        return Physics2D.Raycast(groundChecker.transform.position, Vector2.down, 0.1f, groundLayer);
    }
    //private bool isTouchingWall()
    //{
    //    return Physics2D.Raycast(gameObject.transform.position, Vector2.left, 1f, groundLayer);
    //}
    private void Update()
    {
        if (Physics2D.Raycast(groundChecker.transform.position, Vector2.down, 0.1f, groundLayer))
        {
            CanDoubleJump = true;
        }
    }
    //public void Missles()
    //{
    //    if (fuel < MISSLE_COST) return;
    //    fuel -= MISSLE_COST;
    //}
    public void Jump()
    {
        if (isDashing)
        {
            return;
        }
        if (!isGrounded() && CanDoubleJump)
        {
            rb.gravityScale = 0;
            CanDoubleJump = false;
            rb.linearVelocityY = jumpForce;
        }
        else if (isGrounded())
        {
            rb.gravityScale = 0;
            rb.linearVelocityY = jumpForce;
        }
    }
    private void UnDash()
    {
        isDashing = false;
        rb.gravityScale = 5f;
    }
    public void Dash()
    {
        if (isDashing) return;
        isDashing = true;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(DASH_SPEED * facingDirection, 0f);
        Invoke("UnDash", DASH_TIME);
    }
    public void Attack()
    {
        attackEffect.Emit(1);
        attackHitbox.SetActive(true);
        Invoke("UnAttack", AttackFrames);
    }
    public void VerticalAttack()
    {
        attackHitbox.transform.Rotate(0, 0, 90);
        attackHitbox.transform.localPosition = new Vector3(0, wsg, 0);
    }
    public void UnVerticalAttack()
    {
        attackHitbox.transform.Rotate(0, 0, -90);
        attackHitbox.transform.localPosition = new Vector3(1, 0, 0);
    }
    public void UnAttack()
    {
        attackHitbox.SetActive(false);
    }
    //private void WallCling()
    //{
    //    if (wallCling) return;
    //    wallCling = true;
    //    rb.linearVelocityY = 0;
    //    rb.gravityScale = 0.5f;

    //}
    private void KillPlayer()
    {
        PlayerHealth = 20f;
        gameObject.transform.position = new Vector2(20, 20);
    }
    public void HealthChanged()
    {
        if (PlayerHealth <= 0)
        {
            KillPlayer();
        }
    }
    public void ChangeFacingDirection()
    {
        gameObject.transform.localScale = gameObject.transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            PlayerHealth -= 10f;
            HealthChanged();
        }
    }

    public static int SignOrZero(float value)
    {
        if (value > 0f) return 1;
        if (value < 0f) return -1;
        return 0;
    }    

    private void FixedUpdate()
    { 
        //if (isTouchingWall() && !isGrounded())
        //{
        //    isClinging = true;
        //    WallCling();
        //}
        if (!isDashing)
        {
            //wallCling = false;
            //isClinging = false;
            rb.gravityScale = 5;
        }
        if (isDashing) return;

        Vector2 movingDirection = move.ReadValue<Vector2>();
        float direction = SignOrZero(movingDirection.x);

        if (Mathf.Abs(movingDirection.x) > 0.2)
        {
            rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocityY);
        }
    }
}
