using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class JUMPING_FROM_HELLING_GROUND : MonoBehaviour
{
    [Header("Настройки прыжка")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;

    [Header("Проверка земли")]
    [SerializeField] private float groundCheckDistance = 0.3f;
    [SerializeField] private LayerMask groundMask; // В Inspector выберите Ground, не выбирайте Player

    private Rigidbody rb;
    private Collider col;
    private bool isGrounded;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        if (Input.GetKeyDown(jumpKey))
            jumpRequested = true;
    }

    void FixedUpdate()
    {
        CheckGround();

        if (jumpRequested && isGrounded)
        {
            Jump();
            jumpRequested = false;
        }
        else if (!isGrounded)
        {
            jumpRequested = false; // Отменяем нажатие в воздухе, предотвращаем автоматический прыжок после приземления
        }
    }

    void CheckGround()
    {
        // Испускаем луч из нижней части коллайдера, а не из центра
        Vector3 origin = new Vector3(col.bounds.center.x, col.bounds.min.y + 0.05f, col.bounds.center.z);
        isGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);
    }

    void Jump()
    {
        Debug.Log("HIII");
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void OnDrawGizmosSelected()
    {
        if (col == null) return;
        Vector3 origin = new Vector3(col.bounds.center.x, col.bounds.min.y + 0.05f, col.bounds.center.z);
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(origin, origin + Vector3.down * groundCheckDistance);
    }
}