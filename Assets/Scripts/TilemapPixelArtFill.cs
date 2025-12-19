using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class TilemapPixelArtFill : MonoBehaviour
{
    // ======== Shared memory между сценами (живёт, пока игра запущена)
    static int? sSavedSeed;
    static int sSavedCols;
    static int sSavedRows;

    [Header("Refs")]
    public Tilemap tilemap;
    public TileBase[] variants;     // одинаковый порядок в обеих сценах!

    [Header("Grid size")]
    public int columns = 20;
    public int rows = 10;
    public Vector3Int origin = Vector3Int.zero;

    [Header("Centering")]
    public bool centerOnCamera = true;

    [Header("Animation")]
    public float scaleDuration = 0.25f;
    public float columnStagger = 0.03f;
    public float rowStagger = 0.01f;
    public Ease ease = Ease.OutBack;

    [Header("Flow")]
    public float extraWait = 0.05f;

    void Awake()
    {
        if (!tilemap) tilemap = GetComponent<Tilemap>();
    }

    // ------------------- КНОПКА в первой сцене -------------------
    // В OnClick передай имя следующей сцены.
    public void PlayForwardAndLoad(string nextSceneName)
    {
        // генерим новый seed и запоминаем параметры сетки
        int seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        sSavedSeed = seed;
        sSavedCols = columns;
        sSavedRows = rows;

        if (centerOnCamera) CenterOnCamera();

        // сгенерить и проиграть "рост" 0 -> 1 слева-направо
        GenerateAndReveal(seed, reveal: true);

        float totalTime = ((columns - 1) * columnStagger) + ((rows - 1) * rowStagger) + scaleDuration + extraWait;
        DOVirtual.DelayedCall(totalTime, () => SceneManager.LoadScene(nextSceneName));
    }

    // ------------------- ВТОРАЯ сцена (например, автоматом в Start) -------------------
    // Вызови это в Start второй сцены или вручную.
    public void PlayReverseFromSavedSeed()
    {
        if (sSavedSeed == null)
        {
            Debug.LogWarning("[TilemapPixelArtFill] Seed не найден — сыграю обратную с новым узором.");
            sSavedSeed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            sSavedCols = columns;
            sSavedRows = rows;
        }

        // Важно: размеры сетки должны совпадать с теми, на которых генерили узор.
        columns = sSavedCols;
        rows    = sSavedRows;

        if (centerOnCamera) CenterOnCamera();

        // сгенерить тот же узор по тому же seed, но проиграть "схлопывание" 1 -> 0 справа-налево
        GenerateAndReveal(sSavedSeed.Value, reveal: false);
    }

    // ------------------- Основная генерация + анимация -------------------
    void GenerateAndReveal(int seed, bool reveal)
    {
        if (variants == null || variants.Length < 2)
        {
            Debug.LogError("[TilemapPixelArtFill] Нужно ≥2 тайлов в variants.");
            return;
        }

        tilemap.ClearAllTiles();
        tilemap.RefreshAllTiles();

        // детерминированный рандом
        System.Random rng = new System.Random(seed);

        TileBase[,] picked = new TileBase[columns, rows];
        bool success = TryFillNoAdjDuplicates(picked, rng);
        if (!success) Debug.LogWarning("[TilemapPixelArtFill] Подбор с ограничениями не сошёлся с первого раза (редко).");

        PlaceTiles(picked, reveal);
    }

    bool TryFillNoAdjDuplicates(TileBase[,] picked, System.Random rng)
    {
        // заполняем слева-направо, сверху-вниз (или как удобно) — важно *не менять* порядок между сценами
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                TileBase left = (x > 0) ? picked[x - 1, y] : null;
                TileBase up   = (y > 0) ? picked[x, y - 1] : null;

                List<TileBase> candidates = GetCandidates(left, up);
                if (candidates.Count == 0) return false;

                int idx = rng.Next(candidates.Count);   // детерминированный выбор
                picked[x, y] = candidates[idx];
            }
        }
        return true;
    }

    List<TileBase> GetCandidates(TileBase left, TileBase up)
    {
        var list = new List<TileBase>(variants.Length);
        for (int i = 0; i < variants.Length; i++)
        {
            var t = variants[i];
            if (t == left) continue;
            if (t == up) continue;
            list.Add(t);
        }
        return list;
    }

    void PlaceTiles(TileBase[,] picked, bool reveal)
    {
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                var cell = new Vector3Int(origin.x + x, origin.y + y, 0);
                var tile = picked[x, y];

                tilemap.SetTile(cell, tile);
                tilemap.SetTileFlags(cell, TileFlags.None);

                if (reveal)
                {
                    // рост 0 -> 1; задержка слева-направо
                    tilemap.SetTransformMatrix(cell, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.zero));
                    float delay = x * columnStagger + y * rowStagger;
                    float s = 0f;
                    DOTween.To(() => s, v =>
                    {
                        s = v;
                        tilemap.SetTransformMatrix(cell, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f)));
                    }, 1f, scaleDuration).SetDelay(delay).SetEase(ease);
                }
                else
                {
                    // схлопывание 1 -> 0; задержка СПРАВА-налево (и снизу-вверх для симметрии)
                    tilemap.SetTransformMatrix(cell, Matrix4x4.identity);
                    float rx = (columns - 1 - x);
                    float ry = (rows    - 1 - y);
                    float delay = rx * columnStagger + ry * rowStagger;

                    float s = 1f;
                    DOTween.To(() => s, v =>
                    {
                        s = v;
                        tilemap.SetTransformMatrix(cell, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f)));
                    }, 0f, scaleDuration).SetDelay(delay).SetEase(ease);
                }
            }
        }
        tilemap.RefreshAllTiles();
    }

    void CenterOnCamera()
    {
        var cam = Camera.main;
        if (!cam) return;

        Vector3Int centerCell = tilemap.WorldToCell(cam.transform.position);
        origin = new Vector3Int(centerCell.x - columns / 2, centerCell.y - rows / 2, 0);

        var grid = tilemap.layoutGrid != null ? tilemap.layoutGrid : GetComponentInParent<Grid>();
        Vector3 cell = grid ? grid.cellSize : Vector3.one;

        float offX = (columns % 2 == 0) ? -cell.x * 0.5f : 0f;
        float offY = (rows    % 2 == 0) ? -cell.y * 0.5f : 0f;

        Vector3 p = tilemap.transform.position;
        tilemap.transform.position = new Vector3(p.x + offX, p.y + offY, p.z);
    }
}
