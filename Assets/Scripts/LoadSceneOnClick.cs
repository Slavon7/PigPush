using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class LoadSceneOnClick : MonoBehaviour
{
    [Tooltip("Имя сцены из Build Settings")]
    public string sceneName;

    [Tooltip("Блокировать кнопку, чтобы не было дабл-кликов")]
    public bool disableWhileLoading = true;

    Button _btn;

    void Awake()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(HandleClick);
    }

    void OnDestroy()
    {
        if (_btn != null) _btn.onClick.RemoveListener(HandleClick);
    }

    void HandleClick()
    {
        PlayButtonClickSound();
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("[LoadSceneOnClick] sceneName пустой");
            return;
        }

        if (disableWhileLoading) _btn.interactable = false;

        if (SceneTransition.I != null)
        {
            SceneTransition.I.GoTo(sceneName);     // переход с тайл-анимацией
        }
        else
        {
            // Фолбэк без анимации, если менеджер не найден
            SceneManager.LoadScene(sceneName);
        }
    }
    public void PlayButtonClickSound()
    {
        AudioManager.Instance?.PlayButtonClickSound();
    }
}
