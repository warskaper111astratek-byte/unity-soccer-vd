using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class VelocityVisualizer : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Линия скорости")]
    public LineRenderer velocityLine;

    [Header("Настройки")]
    [Tooltip("Во сколько раз удлинять вектор на экране")]
    public float velocityScale = 0.3f;
    
    [Tooltip("Смещение начала стрелки (например, (0, 1, 0) — над головой)")]
    public Vector3 offset = Vector3.zero;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Переводим линию в мировые координаты, чтобы она могла растягиваться
        if (velocityLine != null)
        {
            velocityLine.useWorldSpace = true;
            velocityLine.positionCount = 2; // Линия состоит из 2 точек: начало и конец
        }
    }

    void Update()
    {
        if (velocityLine == null) return;

        // 1. Точка А: Начало стрелки (позиция персонажа + наше смещение)
        Vector3 startPoint = transform.position + offset;

        // 2. Точка Б: Конец стрелки (начало + текущая скорость Rigidbody)
        // В Unity 6 вместо velocity строго используется linearVelocity
        Vector3 endPoint = startPoint + (Vector3)(rb.linearVelocity * velocityScale);

        // 3. Передаем координаты в Line Renderer
        velocityLine.SetPosition(0, startPoint);
        velocityLine.SetPosition(1, endPoint);
    }
}
