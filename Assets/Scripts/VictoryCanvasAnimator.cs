using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class VictoryCanvasAnimator : MonoBehaviour
{
    [Header("Refs")]
    public CanvasGroup rootGroup;          // CanvasGroup на корне victoryCanvas (если нет — добавь)
    public RectTransform completeImage;    // твоя панель “Complete”
    public RectTransform nextButton;       // кнопка Next (RectTransform)

    [Header("Timings & Ease")]
    public float bgFadeDuration = 0.25f;
    public float completeDropOffset = 280f; // откуда падает (выше цели)
    public float completeDuration = 0.45f;
    public Ease completeEase = Ease.OutBack;

    public float nextDelay = 0.12f;        // задержка появления Next после complete
    public float nextPopScale = 1.1f;      // короткий поп на финише
    public float nextDuration = 0.3f;
    public Ease nextEase = Ease.OutBack;

    public bool useUnscaledTime = true;

    Vector2 completeTargetPos;
    Vector3 nextTargetScale;

    Sequence seq;

    void Awake()
    {
        if (!rootGroup) rootGroup = GetComponent<CanvasGroup>();
        if (!rootGroup) rootGroup = gameObject.AddComponent<CanvasGroup>();

        completeTargetPos = completeImage.anchoredPosition;
        nextTargetScale = nextButton.localScale;
    }

    void OnDisable()
    {
        seq?.Kill();
    }

    public void ResetInitialState()
    {
        seq?.Kill();

        // фон невидимый
        rootGroup.alpha = 0f;
        rootGroup.interactable = false;
        rootGroup.blocksRaycasts = false;

        // complete: старт над целью
        completeImage.anchoredPosition = completeTargetPos + new Vector2(0f, completeDropOffset);

        // next: схлопнут и невиден
        nextButton.localScale = Vector3.zero;
    }

    [ContextMenu("Play In")]
    public void PlayIn()
    {
        seq?.Kill();
        ResetInitialState();

        seq = DOTween.Sequence();
        if (useUnscaledTime) seq.SetUpdate(true);

        // 1) затемняем фон и делаем канвас кликабельным после анимации
        seq.Append(rootGroup.DOFade(1f, bgFadeDuration));

        // 2) “опускаем” CompleteImage
        seq.Append(completeImage.DOAnchorPos(completeTargetPos, completeDuration).SetEase(completeEase));

        // 3) Появление Next c маленьким “попом”
        seq.AppendInterval(nextDelay);
        seq.Append(nextButton.DOScale(nextTargetScale, nextDuration).SetEase(nextEase));
        seq.Append(nextButton.DOPunchScale(Vector3.one * (nextPopScale - 1f), 0.12f, 8, 0.6f));

        // В конце включим интерактивность
        seq.OnComplete(() =>
        {
            rootGroup.interactable = true;
            rootGroup.blocksRaycasts = true;
        });
    }

    [ContextMenu("Play Out")]
    public void PlayOut()
    {
        seq?.Kill();
        seq = DOTween.Sequence();
        if (useUnscaledTime) seq.SetUpdate(true);

        // скрываем всё обратно
        seq.Append(nextButton.DOScale(0f, 0.15f).SetEase(Ease.InBack));
        seq.Join(completeImage.DOAnchorPos(completeTargetPos + new Vector2(0f, completeDropOffset), 0.2f).SetEase(Ease.InBack));
        seq.Join(rootGroup.DOFade(0f, 0.2f));
        seq.OnComplete(() =>
        {
            rootGroup.interactable = false;
            rootGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        });
    }
}