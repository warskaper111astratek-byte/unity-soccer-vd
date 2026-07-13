using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    // Так как Box Collider работает в режиме "Is Trigger",
    // мы используем метод OnTriggerEnter2D вместо OnCollisionEnter2D
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, что в ворота влетел именно мяч (проверка по имени или компоненту)
        if (collision.gameObject.name.Contains("Ball")) 
        {
            // Передаем имя этих конкретных ворот в GameManager для подсчета очков
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GoalScored(gameObject.name);
            }
        }
    }
}
