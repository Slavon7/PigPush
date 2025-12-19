using UnityEngine;
using TMPro;

public class RandomTextDisplay : MonoBehaviour
{
    // Ссылка на TextMeshPro, где будет отображаться текст
    public TMP_Text textMeshPro;

    // Ваш словарь со словами
    private string[] dictionary = {
        "Нюх-Нюх",
        "Хрю-Хрю",
        "Я хочу морковочки =)",
        "Свиня, але розумна!",
        "Морквочка – моє все!",
        "Пустіть мене до діжки!",
        "Обережно! Поросятко в ділі!"
    };

    private void Start()
    {
        if (textMeshPro != null)
        {
            // Выбираем случайный текст из словаря
            string randomText = GetRandomText();

            // Отображаем текст в TextMeshPro
            textMeshPro.text = randomText;
        }
        else
        {
            Debug.LogWarning("TextMeshPro не назначен! Пожалуйста, назначьте TMP_Text в инспекторе.");
        }
    }

    // Метод для получения случайного текста
    private string GetRandomText()
    {
        int randomIndex = Random.Range(0, dictionary.Length);
        return dictionary[randomIndex];
    }
}