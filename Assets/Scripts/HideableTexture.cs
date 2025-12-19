using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class TilemapTransparency : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private float transparencyLevel = 0.3f; // Уровень прозрачности при заходе
    [SerializeField] private float animationDuration = 1f; // Время анимации

    private Color originalColor;

    void Start()
    {
        originalColor = tilemap.color; // Сохраняем исходный цвет тайлмапа
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered the trigger zone.");
            // Проверяем, активен ли объект
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(AnimateTransparency(transparencyLevel)); // Запускаем анимацию
            }
            else
            {
                Debug.LogWarning("GameObject is not active. Cannot start coroutine.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player exited the trigger zone.");
            // Проверяем, активен ли объект
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(AnimateTransparency(1f)); // Запускаем анимацию возврата к нормальной прозрачности
            }
            else
            {
                Debug.LogWarning("GameObject is not active. Cannot start coroutine.");
            }
        }
    }

    private IEnumerator AnimateTransparency(float targetAlpha)
    {
        Color targetColor = originalColor;
        targetColor.a = targetAlpha;

        float elapsedTime = 0f;
        Color currentColor = tilemap.color;

        // Плавное изменение прозрачности
        while (elapsedTime < animationDuration)
        {
            tilemap.color = Color.Lerp(currentColor, targetColor, elapsedTime / animationDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Устанавливаем точно нужный цвет после завершения анимации
        tilemap.color = targetColor;
    }
}
