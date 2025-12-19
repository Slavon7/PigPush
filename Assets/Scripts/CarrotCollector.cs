using UnityEngine;

public class CarrotCollector : MonoBehaviour
{
    private string collectedKey;

    void Start()
    {
        // Унікальний ключ для кожної моркви, залежить від її позиції
        collectedKey = "CarrotCollected_" + transform.position.ToString();
        
        // Перевіряємо, чи морква вже була зібрана
        if (PlayerPrefs.HasKey(collectedKey))
        {
            Destroy(gameObject); // Видаляємо моркву, якщо вона вже зібрана
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Зберігаємо інформацію про зібрану моркву
            PlayerPrefs.SetInt(collectedKey, 1);
            PlayerPrefs.Save();
            
            // Додайте тут логіку, наприклад, збільшення очок
            Debug.Log("Carrot collected!");

            Destroy(gameObject); // Видаляємо моркву
        }
    }
}