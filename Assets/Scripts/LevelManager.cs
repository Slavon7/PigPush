using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    int levelInLock;
    public Button[] buttons;

    void Start()
    {
        levelInLock = PlayerPrefs.GetInt("levels", 1);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = i < levelInLock;
        }
    }


    public void loadLevel(int levelInIndex)
    {
        SceneManager.LoadScene(levelInIndex);
    }
}
