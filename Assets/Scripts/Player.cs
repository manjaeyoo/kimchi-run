using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private static readonly int StateHash = Animator.StringToHash("state");
    [Header("Settings")]
    public float jumpForce;

    [Header("References")]
    public Rigidbody2D rigidbody;
    public Animator animator;
    public BoxCollider2D playerCollider;

    private InputAction jumpAction;

    private bool isGrounded = true;

    private int lives = 3;
    private bool isInvincible = false;

    void Awake() => jumpAction = InputSystem.actions.FindAction("Jump");

    void OnEnable() => jumpAction.performed += OnJump;

    void OnDisable() => jumpAction.performed -= OnJump;

    void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            rigidbody.AddForceY(jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            animator.SetInteger(StateHash, 1);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Platform")
        {
            if (!isGrounded)
            {
                animator.SetInteger(StateHash, 2);
            }
            isGrounded = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("enemy"))
        {
            Destroy(collision.gameObject);
            if (!isInvincible)
            {
                Hit();
            }
        }
        else if (collision.gameObject.CompareTag("food"))
        {
            Destroy(collision.gameObject);
            Heal();
        }
        else if (collision.gameObject.CompareTag("golden"))
        {
            Destroy(collision.gameObject);
            StartInvinsible();
        }
    }

    private void Hit()
    {
        lives--;
        if (lives == 0)
        {
            KillPlayer();
        }
    }

    private void Heal()
    {
        lives = Mathf.Min(3, lives + 1);
    }

    private void StartInvinsible()
    {
        isInvincible = true;
        CancelInvoke(nameof(StopInvinsible));
        Invoke(nameof(StopInvinsible), 5f);
    }

    private void StopInvinsible()
    {
        isInvincible = false;
    }

    private void KillPlayer()
    {
        playerCollider.enabled = false;
        animator.enabled = false;
        rigidbody.AddForceY(jumpForce, ForceMode2D.Impulse);
    }
}
