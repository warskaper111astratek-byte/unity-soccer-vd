using UnityEngine;

public class BoxSpinner : MonoBehaviour
{
    private float totalRotation = 0f;    // Накопленный угол поворота
    private float lastRotationZ = 0f;    // Угол на предыдущем кадре
    private int fullFlips = 0;           // Количество полных оборотов

    void Start()
    {
        // Запоминаем начальный угол ящика при старте
        lastRotationZ = transform.eulerAngles.z;
    }

    void Update()
    {
        // Получаем текущий угол по оси Z (Unity выдает его от 0 до 360)
        float currentRotationZ = transform.eulerAngles.z;

        // Вычисляем, на сколько градусов повернулся ящик за этот конкретный кадр.
        // Mathf.DeltaAngle правильно обрабатывает переход через отметку 0/360 градусов.
        float deltaAngle = Mathf.DeltaAngle(lastRotationZ, currentRotationZ);

        // Прибавляем этот кусочек к общему счетчику (со знаком плюс или минус)
        totalRotation += deltaAngle;

        // Сохраняем текущий угол для следующего кадра
        lastRotationZ = currentRotationZ;

        if((int)Mathf.Abs(totalRotation) % 20 == 0f)
        {
            // Debug.Log(totalRotation);
        }

        // Проверяем: если накопилось 360 градусов (или -360, если крутится в другую сторону)
        if (Mathf.Abs(totalRotation) >= 360f)
        {
            fullFlips++; // Увеличиваем счетчик сальто
            
            // Вычитаем 360 градусов из накопителя, сохраняя остаток (для точности)
            if (totalRotation > 0) totalRotation -= 360f;
            else totalRotation += 360f;

            // Выводим радостное сообщение в консоль!
            Debug.Log("💥 КРУТО! Полных оборотов ящика: " + fullFlips);
        }
    }
}
