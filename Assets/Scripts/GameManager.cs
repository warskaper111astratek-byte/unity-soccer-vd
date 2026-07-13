using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Глобальная ссылка, чтобы ворота могли легко найти этот скрипт
    public static GameManager Instance { get; private set; }

    [Header("Счёт игроков")]
    public int scorePlayer1 = 0;
    public int scorePlayer2 = 0;

    [Header("Настройки мяча")]
    public Transform ball;
    private Vector3 ballStartPositions;

    void Awake()
    {
        // Настройка паттерна Синглтон
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (ball != null)
        {
            ballStartPositions = ball.position;
        }
    }

    // Метод, который вызывается при забитии гола
    public void GoalScored(string goalName)
    {
        // В зависимости от того, в какие ворота влетел мяч, начисляем очки
        // Предположим, левые ворота называются "LeftGoal", правые — "RightGoal"
        if (goalName == "LeftGoal")
        {
            scorePlayer2++; // Если забили в левые ворота, очко получает Игрок 2
            Debug.Log($"Гол в левые ворота! Счёт — Игрок 1: {scorePlayer1} | Игрок 2: {scorePlayer2}");
        }
        else if (goalName == "RightGoal")
        {
            scorePlayer1++; // Если в правые — очко Игроку 1
            Debug.Log($"Гол в правые ворота! Счёт — Игрок 1: {scorePlayer1} | Игрок 2: {scorePlayer2}");
        }

        // ResetBall();
    }

    // Возвращаем мяч в центр поля после гола
    void ResetBall()
    {
        if (ball != null)
        {
            Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
            if (ballRb != null)
            {
                ballRb.linearVelocity = Vector2.zero; // Сбрасываем скорость (Unity 6 стандарт)
                ballRb.angularVelocity = 0f;
            }
            ball.position = ballStartPositions; // Возвращаем в центр
        }
    }
}
