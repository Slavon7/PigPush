using UnityEngine;

public class ReverseOnStart : MonoBehaviour
{
    public TilemapPixelArtFill transition;

    void Start()
    {
        if (!transition) transition = FindObjectOfType<TilemapPixelArtFill>();
        transition.PlayReverseFromSavedSeed();
    }
}
