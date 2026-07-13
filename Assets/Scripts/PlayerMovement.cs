using UnityEngine;
using UnityEngine.InputSystem; // Обязательно

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float speed = 7f;
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private float moveInput;

    //// vectors
    private Vector2 lastCollisionImpulse;
    private Vector2 lastCollisionPoint;
    private float impulseDisplayTimer;

    [Header("Настройки визуализации")]
    public float velocityScale = 0.5f;
    public float impulseScale = 0.1f;
    public float impulseDuration = 1.0f; // Сколько секунд показывать стрелку удара


    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
    }

    // В Unity 6 используем CallbackContext для плавного считывания WASD/Стрелочек
    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 movementVector = context.ReadValue<Vector2>();
        moveInput = movementVector.x;

        // Debug.Log("onMove");
        
        // Разворот спрайта влево/вправо
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    // Метод для прыжка
    public void OnJump(InputAction.CallbackContext context)
    {
        // Проверяем, что кнопка именно НАЖАТА (а не отпущена)
        if (context.started)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

        void Update()
    {
        // 1. Отрисовка текущей скорости (Синяя стрелка)
        Vector2 velocity = rb.linearVelocity; // В Unity 6 вместо velocity используется linearVelocity
        Debug.DrawLine(transform.position, (Vector2)transform.position + velocity * velocityScale, Color.blue);

        // 2. Отрисовка импульса от последнего удара (Красная стрелка)
        if (impulseDisplayTimer > 0)
        {
            Debug.DrawLine(lastCollisionPoint, lastCollisionPoint + lastCollisionImpulse * impulseScale, Color.red);
            impulseDisplayTimer -= Time.deltaTime;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Вычисление точки контакта
        lastCollisionPoint = collision.GetContact(0).point;

        // Расчет приближенного импульса силы: масса * относительная скорость
        // Для точного импульса Unity 6 в Collision2D не всегда дает прямую силу, 
        // поэтому относительная скорость — лучший индикатор силы удара.
        lastCollisionImpulse = collision.relativeVelocity * rb.mass;

        impulseDisplayTimer = impulseDuration;

        // Вывод значений в консоль для тестов
        // Debug.Log($"Удар! Скорость: {rb.linearVelocity.magnitude:F2} м/с, Импульс: {lastCollisionImpulse.magnitude:F2} кг·м/с");
    }


}
