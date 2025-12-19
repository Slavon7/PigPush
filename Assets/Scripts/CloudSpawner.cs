using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [SerializeField] private GameObject cloudPrefab;       // Префаб облака
    [SerializeField] private Sprite[] cloudSprites;        // Массив спрайтов облаков
    [SerializeField] private float minSpawnY = -6f;        // Минимальная высота спавна
    [SerializeField] private float maxSpawnY = 6f;         // Максимальная высота спавна
    [SerializeField] private float minSpeed = 0.5f;        // Минимальная скорость облака
    [SerializeField] private float maxSpeed = 2f;          // Максимальная скорость облака
    [SerializeField] private float spawnInterval = 3f;     // Интервал спавна облаков
    [SerializeField] private Vector2 minMaxScale = new Vector2(0.5f, 1.2f); // Диапазон размера облака
    [SerializeField] private int initialCloudCount = 5;    // Количество облаков для спавна при старте

    private float spawnTimer;
    private int lastSpriteIndex = -1; // Хранит индекс последнего спрайта

    private void Awake()
    {
        // Спавним начальные облака на сцене
        SpawnCloudOnStart();
    }

    private void Update()
    {
        spawnTimer -= Time.deltaTime;
        
        if (spawnTimer <= 0f)
        {
            SpawnCloud();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnCloudOnStart()
{
    // Получаем границы экрана
    float screenHeight = Camera.main.orthographicSize * 2; // Высота экрана
    float screenWidth = screenHeight * Camera.main.aspect; // Ширина экрана

    // Спавним облака в пределах экрана
    for (int i = 0; i < initialCloudCount; i++)
    {
        // Выбираем случайный индекс спрайта, не совпадающий с последним
        int spriteIndex;
        do
        {
            spriteIndex = Random.Range(0, cloudSprites.Length);
        } while (spriteIndex == lastSpriteIndex);

        lastSpriteIndex = spriteIndex; // Сохраняем индекс выбранного спрайта

        // Задаем случайную позицию по Y для облака
        float spawnY = Random.Range(minSpawnY, maxSpawnY);
        
        // Позиция по X будет случайной внутри видимой области экрана
        float spawnX = Random.Range(-screenWidth / 2f, screenWidth / 2f); // В пределах экрана по X

        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        // Создаем облако
        GameObject cloud = Instantiate(cloudPrefab, spawnPosition, Quaternion.identity);

        // Устанавливаем случайный спрайт для облака
        SpriteRenderer spriteRenderer = cloud.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = cloudSprites[spriteIndex];
        }

        // Устанавливаем случайный масштаб
        float randomScale = Random.Range(minMaxScale.x, minMaxScale.y);
        cloud.transform.localScale = new Vector3(randomScale, randomScale, 1f);

        // Устанавливаем случайную скорость облака
        float speed = Random.Range(minSpeed, maxSpeed);
        cloud.AddComponent<CloudMovement>().SetSpeed(speed);
    }
}


    private void SpawnCloud()
    {
        // Выбираем случайный индекс спрайта, не совпадающий с последним
        int spriteIndex;
        do
        {
            spriteIndex = Random.Range(0, cloudSprites.Length);
        } while (spriteIndex == lastSpriteIndex);

        lastSpriteIndex = spriteIndex; // Сохраняем индекс выбранного спрайта

        // Задаем случайную позицию по Y для облака
        float spawnY = Random.Range(minSpawnY, maxSpawnY);
        Vector3 spawnPosition = new Vector3(-15f, spawnY, 0f);

        // Создаем облако
        GameObject cloud = Instantiate(cloudPrefab, spawnPosition, Quaternion.identity);

        // Устанавливаем случайный спрайт для облака
        SpriteRenderer spriteRenderer = cloud.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = cloudSprites[spriteIndex];
        }

        // Устанавливаем случайный масштаб
        float randomScale = Random.Range(minMaxScale.x, minMaxScale.y);
        cloud.transform.localScale = new Vector3(randomScale, randomScale, 1f);

        // Устанавливаем случайную скорость облака
        float speed = Random.Range(minSpeed, maxSpeed);
        cloud.AddComponent<CloudMovement>().SetSpeed(speed);
    }
}