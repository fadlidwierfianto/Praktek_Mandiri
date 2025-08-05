using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PointController : MonoBehaviour
{
    public static PointController Instance;
    public int score = 0;

    [Header("Scene Management")]
    public string loadingSceneName = "LoadingSceneChange";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateAllScoreUI();
    }

    public void AddScore(int amount = 1)
    {
        score += amount;
        UpdateAllScoreUI();
    }

    public void SubtractScore(int amount = 1)
    {
        score -= amount;
        UpdateAllScoreUI();
    }

    public void ResetScore()
    {
        score = 0;
        UpdateAllScoreUI();
    }

    public int GetScore()
    {
        return score;
    }

    public void LoadSceneWithLoading(string targetSceneName)
    {
        AsyncLoader.sceneToLoad = targetSceneName;
        SceneManager.LoadScene(loadingSceneName);
    }

    public void LoadSceneDirect(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    void UpdateAllScoreUI()
    {
        Invoke("DelayedUpdateUI", 0.1f);
    }

    void DelayedUpdateUI()
    {
        ScoreDisplay[] scoreDisplays = FindObjectsOfType<ScoreDisplay>();
        foreach (ScoreDisplay display in scoreDisplays)
        {
            if (display != null)
            {
                display.UpdateScore();
            }
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateAllScoreUI();
    }
}
