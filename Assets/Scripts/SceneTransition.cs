using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition I { get; private set; }

    [Header("Refs")]
    public TileTransitionSettings settings;             // один конфиг на проект
    public TilemapTransitionOverlay overlayPrefab;      // префаб из Resources или сцены

    TilemapTransitionOverlay overlay;
    int currentSeed;

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public void GoTo(string sceneName)
    {
        // создаём оверлей
        if (!overlayPrefab)
            overlayPrefab = Resources.Load<TilemapTransitionOverlay>("TileTransitionOverlay");

        overlay = Instantiate(overlayPrefab);
        DontDestroyOnLoad(overlay.gameObject);
        overlay.Init(settings);

        currentSeed = Random.Range(int.MinValue, int.MaxValue);

        overlay.PlayForward(currentSeed, Camera.main, () =>
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(sceneName);
        });

        var cam = Camera.main ?? FindAnyObjectByType<Camera>();
        overlay.AttachToCamera(cam);                 // ← ДО PlayForward
        overlay.PlayForward(currentSeed, cam, () =>
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(sceneName);
        });
    }

    IEnumerator PlayReverseNextFrame()
    {
        yield return null; // дождались создания новой камеры
        if (!overlay) yield break;

        var cam = Camera.main ?? FindAnyObjectByType<Camera>();
        overlay.AttachToCamera(cam);                 // ← ПЕРЕД PlayReverse
        overlay.PlayReverse(currentSeed, cam, () =>
        {
            if (overlay) Destroy(overlay.gameObject);
            overlay = null;
        });
    }

    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        overlay.PlayReverse(currentSeed, Camera.main, () =>
        {
            Destroy(overlay.gameObject);
            overlay = null;
        });
    }
}
