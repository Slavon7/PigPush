using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using DG.Tweening;

[DefaultExecutionOrder(10000)]
public class TilemapTransitionOverlay : MonoBehaviour
{
    [Header("Refs")]
    public Tilemap tilemap;
    public Grid grid;

    TileTransitionSettings settings;

    [Header("Follow")]
    public bool followCamera = true;
    Camera _cam;

    Vector3Int _origin;
    Vector3 _tileLocalOffset;

    // Добавляем отслеживание активных твинов
    private List<Tween> activeTweens = new List<Tween>();

    public void Init(TileTransitionSettings s)
    {
        settings = s;
        if (!tilemap) tilemap = GetComponentInChildren<Tilemap>();
        if (!grid) grid = GetComponentInChildren<Grid>();
        if (tilemap) tilemap.transform.localPosition = Vector3.zero;
    }

    public void AttachToCamera(Camera cam)
    {
        _cam = cam ? cam : Camera.main;
        AlignToCameraNow();
    }

    void LateUpdate()
    {
        if (followCamera && _cam)
        {
            var cp = _cam.transform.position;
            transform.position = new Vector3(cp.x, cp.y, transform.position.z);
        }
    }

    void AlignToCameraNow()
    {
        if (!_cam) return;
        var cp = _cam.transform.position;
        transform.position = new Vector3(cp.x, cp.y, transform.position.z);
    }

    // ИСПРАВЛЕН: более точный расчёт общей продолжительности
    public float TotalDuration
    {
        get
        {
            if (settings == null) return 1f;

            // Максимальная задержка + продолжительность анимации одного тайла
            float maxColumnDelay = (settings.columns - 1) * settings.columnStagger;
            float maxRowDelay = (settings.rows - 1) * settings.rowStagger;
            float maxDelay = maxColumnDelay + maxRowDelay;

            return maxDelay + settings.scaleDuration + 0.1f; // небольшой запас
        }
    }

    public void PlayForward(int seed, Camera cam, Action onComplete)
    {
        StopAllTweens(); // останавливаем предыдущие анимации
        AttachToCamera(cam);
        if (settings.centerOnCamera) CenterOnCamera(_cam);
        BuildAndAnimate(seed, reveal: true, onComplete);
    }

    public void PlayReverse(int seed, Camera cam, Action onComplete)
    {
        StopAllTweens(); // останавливаем предыдущие анимации
        AttachToCamera(cam);
        if (settings.centerOnCamera) CenterOnCamera(_cam);
        BuildAndAnimate(seed, reveal: false, onComplete);
    }

    // Добавляем метод для остановки всех твинов
    void StopAllTweens()
    {
        foreach (var tween in activeTweens)
        {
            if (tween != null && tween.IsActive())
                tween.Kill();
        }
        activeTweens.Clear();
    }

    void CenterOnCamera(Camera cam)
    {
        var c = cam ? cam : Camera.main;
        if (!c || !tilemap) return;

        Vector3Int centerCell = tilemap.WorldToCell(c.transform.position);

        _origin = new Vector3Int(
            centerCell.x - settings.columns / 2,
            centerCell.y - settings.rows / 2,
            0
        );

        Vector3 cell = grid ? grid.cellSize : Vector3.one;
        float offX = (settings.columns % 2 == 0) ? -cell.x * 0.5f : 0f;
        float offY = (settings.rows % 2 == 0) ? -cell.y * 0.5f : 0f;

        _tileLocalOffset = new Vector3(offX, offY, 0f);
        tilemap.transform.localPosition = _tileLocalOffset;
    }

    // ИСПРАВЛЕН: передаём callback и отслеживаем завершение всех твинов
    void BuildAndAnimate(int seed, bool reveal, Action onComplete = null)
    {
        var v = settings.variants;
        if (v == null || v.Length < 2 || !tilemap)
        {
            Debug.LogError("TilemapTransitionOverlay: settings/variants/tilemap missing");
            onComplete?.Invoke();
            return;
        }

        tilemap.ClearAllTiles();
        tilemap.RefreshAllTiles();

        int cols = settings.columns, rows = settings.rows;
        var rng = new System.Random(seed);
        TileBase[,] picked = new TileBase[cols, rows];

        // детерминированная укладка без одинаковых по сторонам
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                TileBase left = (x > 0) ? picked[x - 1, y] : null;
                TileBase up = (y > 0) ? picked[x, y - 1] : null;

                var candidates = new List<TileBase>(v.Length);
                for (int i = 0; i < v.Length; i++)
                {
                    var t = v[i];
                    if (t == left || t == up) continue;
                    candidates.Add(t);
                }
                if (candidates.Count == 0) candidates.Add(v[rng.Next(v.Length)]);
                picked[x, y] = candidates[rng.Next(candidates.Count)];
            }

        // Счётчик завершённых анимаций
        int totalTiles = cols * rows;
        int completedTiles = 0;

        // выкладываем и анимируем
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                Vector3Int cell = new Vector3Int(_origin.x + x, _origin.y + y, 0);
                var tile = picked[x, y];

                tilemap.SetTile(cell, tile);
                tilemap.SetTileFlags(cell, TileFlags.None);

                float delay = reveal
                    ? x * settings.columnStagger + y * settings.rowStagger
                    : (cols - 1 - x) * settings.columnStagger + (rows - 1 - y) * settings.rowStagger;

                float sFrom = reveal ? 0f : 1f;
                float sTo = reveal ? 1f : 0f;

                tilemap.SetTransformMatrix(cell, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(sFrom, sFrom, 1f)));

                float s = sFrom;
                var tween = DOTween.To(() => s, v2 =>
                {
                    s = v2;
                    // Проверяем, что тайлмап ещё существует
                    if (tilemap != null)
                    {
                        tilemap.SetTransformMatrix(cell, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f)));
                    }
                }, sTo, settings.scaleDuration)
                .SetDelay(delay)
                .SetEase(settings.ease)
                .OnComplete(() =>
                {
                    completedTiles++;
                    // Когда все тайлы завершили анимацию
                    if (completedTiles >= totalTiles)
                    {
                        if (tilemap != null) tilemap.RefreshAllTiles();
                        onComplete?.Invoke();
                    }
                });

                activeTweens.Add(tween);
            }

        tilemap.RefreshAllTiles();
    }

    void OnDestroy()
    {
        StopAllTweens();
    }
}