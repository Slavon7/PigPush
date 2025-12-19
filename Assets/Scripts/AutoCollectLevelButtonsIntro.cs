using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Linq;
using System.Collections.Generic;

public class AutoCollectLevelButtonsIntro : MonoBehaviour
{
    public enum StaggerMode { ByRows, ByColumns, Checkerboard, FromCenter }

    [Header("Сбор таргетов")]
    public bool includeInactive = true;
    public string onlyWithTag = ""; // если нужно фильтровать

    [Header("Эффект")]
    public float startScale = 0.7f;
    public Vector2 startOffset = new Vector2(0, -60f); // небольшой выезд снизу
    public float itemDuration = 0.35f;
    public float stagger = 0.05f;
    public Ease ease = Ease.OutBack;
    public bool fade = true;
    public bool useUnscaledTime = false;

    [Header("Плиточное распределение задержек")]
    public StaggerMode mode = StaggerMode.Checkerboard;

    RectTransform root;
    GridLayoutGroup grid;
    List<RectTransform> items = new List<RectTransform>();
    Sequence seq;

    void Awake()
    {
        root = transform as RectTransform;
        grid = GetComponent<GridLayoutGroup>();
        CollectItems();
    }

    void OnEnable()
    {
        // Убедимся, что грид уже разложил дочерние элементы
        Canvas.ForceUpdateCanvases();
        AnimateIn();
    }

    void OnDisable()
    {
        seq?.Kill();
    }

    void CollectItems()
    {
        items = GetComponentsInChildren<RectTransform>(includeInactive)
            .Where(rt => rt != root)
            .Where(rt => string.IsNullOrEmpty(onlyWithTag) || rt.CompareTag(onlyWithTag))
            .ToList();
    }

    void PrepareInitialStates()
    {
        foreach (var rt in items)
        {
            // начальная позиция и масштаб
            var startPos = rt.anchoredPosition;
            rt.anchoredPosition = startPos + startOffset;
            rt.localScale = Vector3.one * startScale;

            if (fade)
            {
                CanvasGroup cg = rt.GetComponent<CanvasGroup>();
                if (cg == null) cg = rt.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
            }
        }
    }
    
    public void AnimateIn()
    {
        seq?.Kill();
        PrepareInitialStates();

        seq = DOTween.Sequence();
        if (useUnscaledTime) seq.SetUpdate(true);

        int count = items.Count;
        var (rows, cols) = GetGridSize(count);

        for (int i = 0; i < count; i++)
        {
            RectTransform rt = items[i];
            float delay = ComputeDelay(mode, i / cols, i % cols, rows, cols);

            Vector2 targetPos = rt.anchoredPosition - startOffset;
            CanvasGroup cg = fade ? rt.GetComponent<CanvasGroup>() : null;

            var t = DOTween.Sequence()
                .Append(rt.DOAnchorPos(targetPos, itemDuration).SetEase(ease))
                .Join(rt.DOScale(1f, itemDuration).SetEase(ease));

            if (fade && cg != null)
                t.Join(cg.DOFade(1f, itemDuration));

            seq.Insert(delay, t);
        }
    }

    (int rows, int cols) GetGridSize(int count)
    {
        if (grid)
        {
            if (grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount && grid.constraintCount > 0)
            {
                int cols = grid.constraintCount;
                int rows = Mathf.CeilToInt(count / (float)cols);
                return (rows, cols);
            }
            if (grid.constraint == GridLayoutGroup.Constraint.FixedRowCount && grid.constraintCount > 0)
            {
                int rows = grid.constraintCount;
                int cols = Mathf.CeilToInt(count / (float)rows);
                return (rows, cols);
            }
        }
        // Фоллбек: почти квадратная сетка
        int colsGuess = Mathf.CeilToInt(Mathf.Sqrt(count));
        int rowsGuess = Mathf.CeilToInt(count / (float)colsGuess);
        return (rowsGuess, colsGuess);
    }

    float ComputeDelay(StaggerMode m, int row, int col, int rows, int cols)
    {
        switch (m)
        {
            case StaggerMode.ByRows:
                return row * stagger + col * 0.0001f; // мелкий джиттер, чтобы DOTween не сливал одновременные инсерты
            case StaggerMode.ByColumns:
                return col * stagger + row * 0.0001f;
            case StaggerMode.Checkerboard:
                // “шахматка”: сумма координат даёт диагональные волны
                return (row + col) * stagger;
            case StaggerMode.FromCenter:
                // волна из центра сетки
                float cr = (rows - 1) * 0.5f;
                float cc = (cols - 1) * 0.5f;
                float dist = Mathf.Abs(row - cr) + Mathf.Abs(col - cc); // манхэттен
                return dist * stagger;
            default:
                return (row + col) * stagger;
        }
    }
}
