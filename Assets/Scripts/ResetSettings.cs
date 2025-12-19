using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetSettings : MonoBehaviour
{
    public void ResetProgress()
    {
        // Reset the saved level progress
        PlayerPrefs.SetInt("levels", 1); // Reset to the first level or initial state
        Debug.Log("Progress has been reset.");
    }
}
