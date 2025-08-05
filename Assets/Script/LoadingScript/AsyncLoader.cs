using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class AsyncLoader : MonoBehaviour
{
    public static string sceneToLoad;

    [Header("UI Elements")]
    public Slider loadingSlider;
    public TextMeshProUGUI loadingText;

    void Start()
    {
        loadingSlider.value = 0f;
        StartCoroutine(LoadTargetScene());
    }

    IEnumerator LoadTargetScene()
    {
        yield return new WaitForSeconds(0.1f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            loadingSlider.value = progress;

            if (loadingText != null)
            {
                loadingText.text = (progress * 100f).ToString("F0") + "%";
            }
            if (operation.progress >= 0.9f)
            {
                loadingSlider.value = 1f;
                if (loadingText != null)
                    loadingText.text = "100%";

                yield return new WaitForSeconds(0.5f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
