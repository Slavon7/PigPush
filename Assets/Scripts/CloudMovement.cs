using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    private float speed;

    [SerializeField] private float offScreenX = 10f; // Позиция, после которой облако будет уничтожено (10 единиц после правого края)

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    private void Update()
    {
        // Перемещаем облако вправо с заданной скоростью
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // Если облако выходит за пределы экрана + 10 единиц вправо, уничтожаем его
        if (transform.position.x > Camera.main.orthographicSize * Camera.main.aspect + offScreenX)
        {
            Destroy(gameObject);
        }
    }
}
