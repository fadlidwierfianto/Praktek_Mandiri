using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PersentaseController : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider loadingSlider;
    public TextMeshProUGUI loadingText;

    [Header("Settings")]
    public string targetScene = "MainMenu";
    public float loadingDuration = 3f;
    public bool showAdsAfterLoading = true;

    void Start()
    {
        loadingSlider.value = 0f;
        StartCoroutine(InitialLoad());
    }

    IEnumerator InitialLoad()
    {
        float elapsedTime = 0f;

        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / loadingDuration;

            loadingSlider.value = progress;

            if (loadingText != null)
            {
                loadingText.text = (progress * 100f).ToString("F0") + "%";
            }

            yield return null;
        }

        loadingSlider.value = 1f;
        if (loadingText != null)
            loadingText.text = "100%";

        yield return new WaitForSeconds(0.5f);

        if (showAdsAfterLoading)
        {
            Debug.Log("Attempting to show ads...");

            if (InterstitialAdsControllerV1.Instance == null)
            {
                Debug.LogWarning("InterstitialAdsController Instance is null!");
                SceneManager.LoadScene(targetScene);
                yield break;
            }

            yield return new WaitForSeconds(1f);

            bool adShown = InterstitialAdsControllerV1.Instance.TryShowAd();

            if (adShown)
            {
                Debug.Log("Ad shown successfully, waiting for it to close...");

                bool adFinished = false;
                System.Action onAdClosedAction = () =>
                {
                    Debug.Log("Ad closed!");
                    adFinished = true;
                };

                InterstitialAdsControllerV1.Instance.OnAdClosed += onAdClosedAction;

                float timeout = 15f;
                float timer = 0f;

                while (!adFinished && timer < timeout)
                {
                    timer += Time.deltaTime;
                    yield return null;
                }

                InterstitialAdsControllerV1.Instance.OnAdClosed -= onAdClosedAction;

                if (timer >= timeout)
                {
                    Debug.LogWarning("Ad timeout reached!");
                }
            }
            else
            {
                Debug.LogWarning("Failed to show ad, proceeding to next scene");
            }
        }

        SceneManager.LoadScene(targetScene);
    }
}
