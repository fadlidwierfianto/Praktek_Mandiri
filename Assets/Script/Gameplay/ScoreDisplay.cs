using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreTextTMP;

    [Header("Display Settings")]
    public string prefix = "Score Kamu: ";
    public bool updateEveryFrame = false;

    void Start()
    {
        StartCoroutine(DelayedStart());
    }

    IEnumerator DelayedStart()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        UpdateScore();
    }

    public void UpdateScore()
    {
        if (PointController.Instance != null)
        {
            string scoreValue = prefix + PointController.Instance.GetScore().ToString();

            if (scoreTextTMP != null)
            {
                scoreTextTMP.text = scoreValue;
            }
        }
    }

    void Update()
    {
        if (updateEveryFrame)
        {
            UpdateScore();
        }
    }

    public void RefreshScore()
    {
        UpdateScore();
    }
}
