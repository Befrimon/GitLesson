using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction_H;
    [SerializeField] private InputActionReference moveAction_V;

    [Header("Player move (или как повезёт)")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float respawnHeight = -8f;

    [Header("Весёлый мусор")]
    [SerializeField] private GameObject poopPrefab; // Можно оставить пустым, код сам слепит
    [SerializeField] private float fartJumpForce = 12f;

    private CharacterController _controller;
    private Vector3 _spawnPosition;
    private Vector3 _movement;
    private float _verticalSpeed;
    private float _chaosMultiplier = 1f;
    private int _poopCounter = 0;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _spawnPosition = transform.position;
        Debug.Log("Добро пожаловать в симулятор страданий. Нажми Пробел, чтобы облегчиться.");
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

        // Внезапный приступ шизы (шанс 0.5% каждый кадр)
        if (Random.value < 0.005f)
        {
            _chaosMultiplier = Random.Range(-2.5f, 3.5f);
            Debug.Log($"Ой! Внезапный модификатор скорости: {_chaosMultiplier:F1}x");
        }

        // Тряска и плющение при движении
        if (_movement.sqrMagnitude > 0.01f)
        {
            float wobble = Mathf.Sin(Time.time * 25f) * 0.2f;
            transform.localScale = new Vector3(1f + wobble, 1f - wobble, 1f + wobble);
        }

        // Тот самый пробел из прошлого вопроса!
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            DoFunnyStuff();
        }
    }

    private void FixedUpdate()
    {
        if (_controller.isGrounded && _verticalSpeed < 0f) _verticalSpeed = -2f;
        _verticalSpeed += gravity * Time.fixedDeltaTime;

        Vector3 finalMove = (_movement * moveSpeed * _chaosMultiplier + Vector3.up * _verticalSpeed) * Time.fixedDeltaTime;
        _controller.Move(finalMove);

        // Немного крутим бедолагу в полёте
        if (!_controller.isGrounded)
        {
            transform.Rotate(Vector3.up, 360f * Time.fixedDeltaTime);
        }

        if (transform.position.y < respawnHeight) Respawn();
    }

    private void DoFunnyStuff()
    {
        // Реактивный прыжок
        _verticalSpeed = fartJumpForce;
        _poopCounter++;

        Vector3 spawnPos = transform.position - transform.forward * 0.6f + Vector3.down * 0.5f;
        GameObject drop;

        if (poopPrefab != null)
        {
            drop = Instantiate(poopPrefab, spawnPos, Random.rotation);
        }
        else
        {
            // Процедурная генерация шедевра
            drop = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            drop.transform.position = spawnPos;
            drop.transform.localScale = new Vector3(0.3f, 0.25f, 0.3f);
            drop.GetComponent<Renderer>().material.color = new Color(0.36f, 0.2f, 0.09f);
            
            var rb = drop.AddComponent<Rigidbody>();
            rb.AddForce((-transform.forward + Vector3.down) * 5f, ForceMode.Impulse);
        }

        drop.name = $"Сюрприз_#{_poopCounter}";
        Destroy(drop, 15f); // Убираем за собой через 15 секунд, мы же культурные

        Debug.Log($"[Пробел] Сброшен балласт #{_poopCounter}! Тяга пошла!");
    }

    private void Respawn()
    {
        _controller.enabled = false;
        transform.position = _spawnPosition;
        // Переворачиваем игрока вверх ногами при респавне, пусть мучается
        transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 180f);
        _controller.enabled = true;
        _verticalSpeed = 0f;
        _chaosMultiplier = 1f;

        Debug.Log("Ты упал. Мир перевернулся. Буквально.");
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Coin"))
        {
            StaticHolder.coins++;
            Destroy(collider.gameObject);

            // Монетки радиоактивные: меняем размер игрока
            float randomSize = Random.Range(0.3f, 2.5f);
            transform.localScale = Vector3.one * randomSize;

            string[] insults = {
                "Монетка твоя, но какой ценой?",
                "Капитализм меняет людей...",
                $"Монет в кармане: {StaticHolder.coins}. Счастья: 0.",
                "Осторожно, она была радиоактивной!"
            };
            Debug.Log(insults[Random.Range(0, insults.Length)]);
        }
    }
}
