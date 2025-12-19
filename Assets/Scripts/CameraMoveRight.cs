using UnityEngine;

public class CameraLoop : MonoBehaviour
{
    public float moveSpeed = 2f; // Скорость перемещения камеры
    public Transform startPoint; // Точка телепортации камеры в начало
    public Transform endPoint;   // Точка столкновения для телепортации

    void Update()
    {
        // Движение камеры вправо
        transform.position += Vector3.right * moveSpeed * Time.deltaTime;

        // Проверка на столкновение с endPoint
        if (transform.position.x >= endPoint.position.x)
        {
            TeleportToStart();
        }
    }

    void TeleportToStart()
    {
        // Телепортация камеры на startPoint
        transform.position = new Vector3(startPoint.position.x, transform.position.y, transform.position.z);
    }
}