using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private static readonly int StateHash = Animator.StringToHash("state");
    [Header("Settings")]
    public float jumpForce;

    [Header("References")]
    public Rigidbody2D playerRigidbody;
    public Animator playerAnimator;

    private InputAction jumpAction;

    private bool isGrounded = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Awake() => jumpAction = InputSystem.actions.FindAction("Jump");

    void OnEnable() => jumpAction.performed += OnJump;

    void OnDisable() => jumpAction.performed -= OnJump;

    void OnJump(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            playerRigidbody.AddForceY(jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            playerAnimator.SetInteger(StateHash, 1);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Platform")
        {
            if (!isGrounded)
            {
                playerAnimator.SetInteger(StateHash, 2);
            }
            isGrounded = true;
        }
    }
}
