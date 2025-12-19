using UnityEngine;
using UnityEngine.Tilemaps;
using DG.Tweening;

[CreateAssetMenu(menuName = "Transitions/Tile Transition Settings")]
public class TileTransitionSettings : ScriptableObject
{
    [Header("Tiles")]
    public TileBase[] variants;

    [Header("Grid")]
    public int columns = 20;
    public int rows = 10;

    [Header("Animation")]
    public float scaleDuration = 0.25f;
    public float columnStagger = 0.03f;
    public float rowStagger = 0.01f;
    public Ease ease = Ease.OutBack;

    [Header("Placement")]
    public bool centerOnCamera = true;
}