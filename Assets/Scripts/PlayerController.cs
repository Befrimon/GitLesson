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

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Coin"))
        {
            StaticHolder.coins++;
            Destroy(collider.gameObject);
        }
    }
}
