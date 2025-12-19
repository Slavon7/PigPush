using UnityEngine;

public class TriggerCanvasToggle : MonoBehaviour
{
    // Ссылка на Canvas, который нужно отображать/скрывать
    public Canvas targetCanvas;

    private void Start()
    {
        if (targetCanvas != null)
        {
            // Скрываем Canvas при старте
            targetCanvas.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Target Canvas не задан! Пожалуйста, назначьте Canvas в инспекторе.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем, является ли объект игроком
        if (other.CompareTag("Player"))
        {
            if (targetCanvas != null)
            {
                targetCanvas.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Проверяем, является ли объект игроком
        if (other.CompareTag("Player"))
        {
            if (targetCanvas != null)
            {
                targetCanvas.gameObject.SetActive(false);
            }
        }
    }
}