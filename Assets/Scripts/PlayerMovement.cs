using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 8f;
    public float gravity = -20f;

    private CharacterController controller;
    private Animator anim;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
        HandleCrouch();
        ApplyGravity();
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");

        Vector3 move = new Vector3(0, 0, h).normalized;
        controller.Move(move * moveSpeed * Time.deltaTime);

        anim.SetFloat("Speed", Mathf.Abs(h));
    }

    void HandleJump()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            velocity.y = jumpForce;
            anim.SetBool("IsJumping", true);
        }

        if (isGrounded && anim.GetBool("IsJumping"))
            anim.SetBool("IsJumping", false);
    }

    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.S))
            anim.SetBool("IsCrouching", true);

        if (Input.GetKeyUp(KeyCode.S))
            anim.SetBool("IsCrouching", false);
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}