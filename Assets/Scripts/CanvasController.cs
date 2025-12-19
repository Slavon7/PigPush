using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasController : MonoBehaviour
{
    public Canvas targetCanvas; // Ссылка на ваш Canvas

    // Метод для открытия Canvas
    public void OpenCanvas()
    {
        if (targetCanvas != null)
        {
            targetCanvas.gameObject.SetActive(true); // Включает Canvas
            PlayButtonClickSound();
        }
    }

    // Метод для закрытия Canvas
    public void CloseCanvas()
    {
        if (targetCanvas != null)
        {
            targetCanvas.gameObject.SetActive(false); // Выключает Canvas
            PlayButtonClickSound();
        }
    }
    public void PlayButtonClickSound()
    {
        AudioManager.Instance.PlayButtonClickSound();
    }
}
