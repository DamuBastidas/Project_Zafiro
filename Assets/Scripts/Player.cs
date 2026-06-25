using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody2D _rigidbody;
    [SerializeField] private bool isGrounded;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;

    private bool isFacingRight = true;

    [SerializeField]
    private Shuriken _shuriken;
    [SerializeField]
    private Transform _firePoint;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer; // Assign 'Ground' layer in Inspector
    [SerializeField] private float groundCheckDistance = 0.1f; // Distance to check down
    [SerializeField] private Transform groundCheckPoint;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        CheckGround();

        HandleMovement();
        HandleJump();
    }

    private void HandleMovement()
    {
        Vector2 _moveInput = _moveAction.ReadValue<Vector2>();
        // Preserve Y linearVelocity (gravity/jump) while setting X linearVelocity
        _rigidbody.linearVelocity = new Vector2(_moveInput.x * moveSpeed, _rigidbody.linearVelocity.y);

        if (_moveInput.x < -0.1f && isFacingRight) Flip();
        else if (_moveInput.x > 0.1f && !isFacingRight) Flip();
    }

    private void HandleJump()
    {
        if (_jumpAction.WasPressedThisFrame() && isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void attack()
    {   
        Vector2 spawnPosition = _firePoint.position;
        
        _shuriken.SetDirection(isFacingRight);
        Instantiate(_shuriken, spawnPosition, Quaternion.identity);
    }

    
    private void CheckGround()
    {
        // Cast a ray from the check point straight down
        // We use 'groundLayer' to ensure we only hit ground objects, not the player or enemies
        RaycastHit2D hit = Physics2D.Raycast(
            groundCheckPoint.position, 
            Vector2.down, 
            groundCheckDistance, 
            groundLayer
        );

        // Visualize the ray in the Scene view (Green = Grounded, Red = Air)
        Debug.DrawRay(groundCheckPoint.position, Vector2.down * groundCheckDistance, hit.collider != null ? Color.green : Color.red);

        isGrounded = hit.collider != null;
    }
}