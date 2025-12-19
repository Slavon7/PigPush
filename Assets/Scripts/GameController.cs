using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject victoryCanvas;
    [SerializeField] private GameObject completeImage;
    [SerializeField] private VictoryCanvasAnimator victoryAnimator; // <-- ссылка на компонент из п.1
    public bool isGameOver = false;

    private void Start()
    {
        victoryCanvas.SetActive(false);
        completeImage.SetActive(false);
        isGameOver = false;
        Time.timeScale = 1;
    }

    public void ShowVictoryCanvas()
    {
        victoryCanvas.SetActive(true);
        completeImage.SetActive(true);
        isGameOver = true;
        Vibrate(40);

        // Запускаем анимацию DOTween
        if (!victoryAnimator)
            victoryAnimator = victoryCanvas.GetComponent<VictoryCanvasAnimator>();

        if (victoryAnimator)
            victoryAnimator.PlayIn();
    }

    public void RestartGame()
    {
        // Если хочешь анимировать скрытие — вызови PlayOut, затем в OnComplete скрывай сцену
        if (victoryAnimator && victoryCanvas.activeSelf)
            victoryAnimator.PlayOut();

        isGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Vibrate(int milliseconds)
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        if (vibrator != null) vibrator.Call("vibrate", milliseconds);
        #else
        Handheld.Vibrate();
        #endif
    }
}
