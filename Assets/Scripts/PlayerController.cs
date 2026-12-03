using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction_H;
    [SerializeField] private InputActionReference moveAction_V;

    [Header("Player move")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float respawnHeight = -8f;

    private CharacterController _controller;
    private Vector3 _spawnPosition;
    private Vector3 _movement;
    private float _verticalSpeed;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _spawnPosition = transform.position;
    }

    private void OnEnable()
    {
        moveAction_H.action.Enable();
        moveAction_V.action.Enable();
    }
    private void OnDisable()
    {
        moveAction_H.action.Disable();
        moveAction_V.action.Disable();
    }

    private void Update()
    {
        var x = moveAction_H.action.ReadValue<float>();
        var y = moveAction_V.action.ReadValue<float>();
        _movement = Vector3.ClampMagnitude(new Vector3(x, 0f, y), 1f);
    }

    private void FixedUpdate()
    {
        if (_controller.isGrounded && _verticalSpeed < 0f) _verticalSpeed = -2f;
        _verticalSpeed += gravity * Time.fixedDeltaTime;
        _controller.Move((_movement * moveSpeed + Vector3.up * _verticalSpeed) * Time.fixedDeltaTime);

        if (transform.position.y < respawnHeight) Respawn();
    }

    private void Respawn()
    {
        _controller.enabled = false;
        transform.position = _spawnPosition;
        _controller.enabled = true;
        _verticalSpeed = 0f;
    }

[RequireComponent(typeof(CharacterController))]
public class AdvancedJumpController : MonoBehaviour
{
    [Header("Настройки движения")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Настройки прыжка")]
    [SerializeField] private float jumpHeight = 2.5f;
    [SerializeField] private float gravity = -25f;
    [SerializeField] private float fallMultiplier = 2.2f;
    [SerializeField] private float lowJumpMultiplier = 2.0f;

    [Header("Улучшение отзывчивости (Game Feel)")]
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.15f;
    [SerializeField] private int maxExtraJumps = 1; // 1 = двойной прыжок

    [Header("Проверка земли")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.25f;
    [SerializeField] private LayerMask groundMask;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private int extraJumpsLeft;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        CheckGround();
        HandleTimers();
        HandleMovement();
        HandleJumpInput();
        ApplyGravity();
    }

    private void CheckGround()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            extraJumpsLeft = maxExtraJumps;

            // Сбрасываем вертикальную скорость при приземлении
            if (velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }
    }

    private void HandleTimers()
    {
        if (!isGrounded)
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        if (move.magnitude > 1f)
        {
            move.Normalize();
        }

        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    private void HandleJumpInput()
    {
        if (jumpBufferCounter > 0f)
        {
            // Обычный прыжок (с земли или с учетом Coyote Time)
            if (coyoteTimeCounter > 0f)
            {
                PerformJump();
                coyoteTimeCounter = 0f;
                jumpBufferCounter = 0f;
            }
            // Дополнительный прыжок в воздухе (двойной прыжок)
            else if (extraJumpsLeft > 0)
            {
                PerformJump();
                extraJumpsLeft--;
                jumpBufferCounter = 0f;
            }
        }
    }

    private void PerformJump()
    {
        // Физическая формула расчета начальной скорости для достижения точной высоты
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void ApplyGravity()
    {
        if (velocity.y < 0)
        {
            // Ускоренное падение
            velocity.y += gravity * fallMultiplier * Time.deltaTime;
        }
        else if (velocity.y > 0 && !Input.GetButton("Jump"))
        {
            // Обрезка прыжка, если игрок рано отпустил кнопку
            velocity.y += gravity * lowJumpMultiplier * Time.deltaTime;
        }
        else
        {
            // Стандартная гравитация при подъеме
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    // Отрисовка сферы проверки земли в редакторе
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
    }
}

}
