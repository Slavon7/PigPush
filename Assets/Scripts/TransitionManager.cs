using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance;

    [Header("UI")]
    [SerializeField] CanvasGroup fader;     // чёрный CanvasGroup
    [SerializeField] float fadeDuration = 0.35f;

    [Header("Audio (опционально)")]
    [SerializeField] bool crossfadeMusic = true;
    [SerializeField] float musicFade = 0.35f;

    bool busy;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        if (fader)
        {
            fader.alpha = 0f;
            fader.interactable = false;
            fader.blocksRaycasts = false;
        }
    }

    public void LoadSceneSmooth(string sceneName)    => StartCoroutine(DoLoad(sceneName));
    public void LoadSceneSmooth(int buildIndex)      => StartCoroutine(DoLoad(buildIndex));

    IEnumerator DoLoad(string sceneName)
    {
        if (busy) yield break; busy = true;

        // Блокируем клики во время перехода
        if (fader) { fader.blocksRaycasts = true; fader.interactable = true; }

        // Плавно затемняем
        yield return Fade(1f);

        // Плавно приглушаем музыку (опционально)
        if (crossfadeMusic && AudioManager.Instance && AudioManager.Instance.musicSource)
            yield return AudioManager.Instance.musicSource.DOFade(0f, musicFade).SetUpdate(true).WaitForCompletion();

        // Грузим асинхронно
        var op = SceneManager.LoadSceneAsync(sceneName);
        yield return op; // дождаться загрузки

        // Возвращаем громкость
        if (crossfadeMusic && AudioManager.Instance && AudioManager.Instance.musicSource)
            AudioManager.Instance.musicSource.DOFade(1f, musicFade).SetUpdate(true);

        // Плавно проявляем
        yield return Fade(0f);

        if (fader) { fader.blocksRaycasts = false; fader.interactable = false; }
        busy = false;
    }

    IEnumerator DoLoad(int buildIndex)
    {
        if (busy) yield break; busy = true;
        if (fader) { fader.blocksRaycasts = true; fader.interactable = true; }

        yield return Fade(1f);

        if (crossfadeMusic && AudioManager.Instance && AudioManager.Instance.musicSource)
            yield return AudioManager.Instance.musicSource.DOFade(0f, musicFade).SetUpdate(true).WaitForCompletion();

        var op = SceneManager.LoadSceneAsync(buildIndex);
        yield return op;

        if (crossfadeMusic && AudioManager.Instance && AudioManager.Instance.musicSource)
            AudioManager.Instance.musicSource.DOFade(1f, musicFade).SetUpdate(true);

        yield return Fade(0f);

        if (fader) { fader.blocksRaycasts = false; fader.interactable = false; }
        busy = false;
    }

    Tween fadeTween;
    IEnumerator Fade(float target)
    {
        if (!fader) yield break;
        fadeTween?.Kill();
        fadeTween = fader.DOFade(target, fadeDuration).SetUpdate(true); // SetUpdate — не зависит от Time.timeScale
        yield return fadeTween.WaitForCompletion();
    }
}