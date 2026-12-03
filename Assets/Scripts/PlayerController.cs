using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerController : MonoBehaviour
{
    [Header("Player move")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 70f;
    [SerializeField] private float respawnHeight = -8f;

    private Vector3 _spawnPosition;
    private Rigidbody rb;
    private float x_move;
    private float z_move;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        _spawnPosition = transform.position;
    }

    private void Update()
    {
        x_move = Input.GetAxisRaw("Horizontal");
        z_move = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(new Vector3(0f, jumpForce, 0f), ForceMode.Impulse);
        }

        if (transform.position.y < respawnHeight) Respawn();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(x_move * moveSpeed, rb.linearVelocity.y, z_move * moveSpeed);
    }

    private void Respawn()
    {
        transform.position = _spawnPosition;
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
