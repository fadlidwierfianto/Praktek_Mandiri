using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneLoader : MonoBehaviour
{
    [Header("Scene Names")]
    public string mainMenuScene = "MainMenu";
    public string gameplayScene = "Gameplay";
    public string loadingScene = "LoadingScene";

    // Method untuk button "Start Game"
    public void StartGame()
    {
        if (PointController.Instance != null)
        {
            PointController.Instance.LoadSceneWithLoading(gameplayScene);
        }
    }

    // Method untuk button "Back to Menu"
    public void BackToMenu()
    {
        if (PointController.Instance != null)
        {
            PointController.Instance.LoadSceneWithLoading(mainMenuScene);
        }
    }

    // Method untuk button skor
    public void AddScore(int amount = 1)
    {
        if (PointController.Instance != null)
        {
            PointController.Instance.AddScore(amount);
        }
    }

    public void SubtractScore(int amount = 1)
    {
        if (PointController.Instance != null)
        {
            PointController.Instance.SubtractScore(amount);
        }
    }
}
