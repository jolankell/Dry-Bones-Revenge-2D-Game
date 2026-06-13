using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private float delayTime = 3.0f;
    [SerializeField] private string mainMenuSceneName = "Menu";
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1.0f;

    void Start()
    {
        if (fadeCanvasGroup == null)
        {
            fadeCanvasGroup = GetComponentInChildren<CanvasGroup>();
        }

        StartCoroutine(FadeAndReturnRoutine());
    }

    IEnumerator FadeAndReturnRoutine()
    {
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                fadeCanvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
        }

        float waitAfterFade = Mathf.Max(0f, delayTime - fadeDuration);
        yield return new WaitForSeconds(waitAfterFade);

        SceneManager.LoadScene(mainMenuSceneName);
    }
}