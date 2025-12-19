using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class BoxGoalManager : MonoBehaviour
{
    [SerializeField] private GameController gameController;
    [SerializeField] private BoxGoal[] boxGoals;

    private int totalBoxes = 0;
    private int boxesInGoals = 0;
    private bool hasWon = false; // <-- чтобы не триггерить повторно

    void Start()
    {
        totalBoxes = GameObject.FindGameObjectsWithTag("ObjToPush").Length;
    }

    public void BoxInGoal()
    {
        if (hasWon) return;

        boxesInGoals++;

        if (boxesInGoals == totalBoxes)
        {
            hasWon = true;
            Debug.Log("Перемога!");

            // 1) звук победы
            if (AudioManager.Instance != null) 
                AudioManager.Instance.PlayVictory();

            // 2) разблокировка уровня
            UnlockLevel();

            // 3) показать победный канвас
            gameController.ShowVictoryCanvas();
        }
    }

    public void UnlockLevel()
    {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        if (currentLevel >= PlayerPrefs.GetInt("levels"))
        {
            PlayerPrefs.SetInt("levels", currentLevel + 1);
            PlayerPrefs.Save();
        }
    }

    public void BoxOutGoal()
    {
        if (hasWon) return; // после победы не трогаем счётчик
        if (boxesInGoals > 0)
            boxesInGoals--;
    }
}