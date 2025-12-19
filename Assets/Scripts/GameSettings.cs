using UnityEngine;

public class GameSettings : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60; // Установить ограничение на 60 FPS
    }
}