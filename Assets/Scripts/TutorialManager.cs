using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private GameObject tutorialPanel; // Панель или UI для туториала

    void Start()
    {
        ShowTutorial(); // Показываем туториал каждый раз при запуске сцены
    }

    private void ShowTutorial()
    {
        tutorialPanel.SetActive(true);
        // Логика отображения подсказок или инструкций
    }

    // Метод для завершения туториала, который можно привязать к кнопке "Продолжить"
    public void EndTutorial()
    {
        tutorialPanel.SetActive(false);
    }
}
