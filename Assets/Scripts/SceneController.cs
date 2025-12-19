using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void LoadTrack(int trackNumber)
    {
        AudioManager.Instance?.PlayTrack(trackNumber);
    }

    public void LoadSceneByName(string sceneName)
    {
        PlayButtonClickSound();
        if (TransitionManager.Instance != null)
            TransitionManager.Instance.LoadSceneSmooth(sceneName);
        else
            SceneManager.LoadScene(sceneName); // запасной путь, если менеджер не в сцене
    }

    public void LoadSceneById(int sceneId)
    {
        PlayButtonClickSound();
        if (TransitionManager.Instance != null)
            TransitionManager.Instance.LoadSceneSmooth(sceneId);
        else
            SceneManager.LoadScene(sceneId);
    }

    public void LoadNextScene()
    {
        PlayButtonClickSound();
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings)
        {
            if (TransitionManager.Instance != null)
                TransitionManager.Instance.LoadSceneSmooth(next);
            else
                SceneManager.LoadScene(next);
        }
        else
        {
            Debug.LogWarning("Следующая сцена не найдена. Вероятно, это последняя сцена.");
        }
    }

    public void ReloadCurrentScene()
    {
        PlayButtonClickSound();
        int cur = SceneManager.GetActiveScene().buildIndex;
        if (TransitionManager.Instance != null)
            TransitionManager.Instance.LoadSceneSmooth(cur);
        else
            SceneManager.LoadScene(cur);
    }

    public void ExitGame()
    {
        PlayButtonClickSound();
        Application.Quit();
    }

    public void PlayButtonClickSound()
    {
        AudioManager.Instance?.PlayButtonClickSound();
    }

    public void OpenWebsite(string url)
    {
        if (!string.IsNullOrEmpty(url)) Application.OpenURL(url);
        else Debug.LogWarning("URL не задан!");
    }
}
