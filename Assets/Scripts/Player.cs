using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float jumpForce;

    [Header("References")]
    public Rigidbody2D playerRigidbody;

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
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Platform")
        {
            isGrounded = true;
        }
    }
}
