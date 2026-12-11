using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    private static SceneTransition instance;
    private Image fadeImage;
    private bool isTransitioning;

    private static SceneTransition EnsureInstance()
    {
        if (instance == null)
        {
            GameObject go = new GameObject("SceneTransition");
            instance = go.AddComponent<SceneTransition>();
            DontDestroyOnLoad(go);

            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;

            go.AddComponent<GraphicRaycaster>();

            GameObject imgGo = new GameObject("FadeOverlay");
            imgGo.transform.SetParent(go.transform, false);

            RectTransform rt = imgGo.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            instance.fadeImage = imgGo.AddComponent<Image>();
            instance.fadeImage.color = new Color(0f, 0f, 0f, 0f);
            instance.fadeImage.raycastTarget = false;
        }
        return instance;
    }

    public static void Load(string sceneName, float fadeOutDuration = 0.11f, Action onBeforeActivate = null)
    {
        SceneTransition st = EnsureInstance();
        if (st.isTransitioning)
        {
            return;
        }
        st.StartCoroutine(st.LoadRoutine(sceneName, fadeOutDuration, 0.13f, onBeforeActivate));
    }

    private IEnumerator LoadRoutine(string sceneName, float fadeOutDuration, float fadeInDuration, Action onBeforeActivate)
    {
        isTransitioning = true;
        fadeImage.raycastTarget = true;

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        if (op == null)
        {
            Time.timeScale = 1f;
            if (onBeforeActivate != null)
            {
                onBeforeActivate();
            }
            SceneManager.LoadScene(sceneName);
            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            fadeImage.raycastTarget = false;
            isTransitioning = false;
            yield break;
        }

        op.allowSceneActivation = false;

        float elapsed = 0f;
        float outDur = Mathf.Max(0.01f, fadeOutDuration);
        while (elapsed < outDur)
        {
            elapsed += Time.unscaledDeltaTime;
            float a = Mathf.Clamp01(elapsed / outDur);
            fadeImage.color = new Color(0f, 0f, 0f, a);
            yield return null;
        }
        fadeImage.color = new Color(0f, 0f, 0f, 1f);

        while (op.progress < 0.9f)
        {
            yield return null;
        }

        Time.timeScale = 1f;
        if (onBeforeActivate != null)
        {
            onBeforeActivate();
        }
        op.allowSceneActivation = true;

        while (!op.isDone)
        {
            yield return null;
        }

        elapsed = 0f;
        float inDur = Mathf.Max(0.01f, fadeInDuration);
        while (elapsed < inDur)
        {
            elapsed += Time.unscaledDeltaTime;
            float a = 1f - Mathf.Clamp01(elapsed / inDur);
            fadeImage.color = new Color(0f, 0f, 0f, a);
            yield return null;
        }

        fadeImage.color = new Color(0f, 0f, 0f, 0f);
        fadeImage.raycastTarget = false;
        isTransitioning = false;
    }
}
