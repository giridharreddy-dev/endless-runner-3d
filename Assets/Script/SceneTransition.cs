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

    public static bool IsTransitioning
    {
        get { return instance != null && instance.isTransitioning; }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureFadeOverlay();
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private void EnsureFadeOverlay()
    {
        if (fadeImage != null)
        {
            return;
        }

        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
        }
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        if (GetComponent<GraphicRaycaster>() == null)
        {
            gameObject.AddComponent<GraphicRaycaster>();
        }

        GameObject imgGo = new GameObject("FadeOverlay");
        imgGo.transform.SetParent(transform, false);

        RectTransform rt = imgGo.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        fadeImage = imgGo.AddComponent<Image>();
        fadeImage.color = new Color(0f, 0f, 0f, 0f);
        fadeImage.raycastTarget = false;
    }

    private static SceneTransition EnsureInstance()
    {
        if (instance == null)
        {
            GameObject go = new GameObject("SceneTransition");
            SceneTransition st = go.AddComponent<SceneTransition>();
            if (instance == null)
            {
                instance = st;
                DontDestroyOnLoad(go);
            }
            instance.EnsureFadeOverlay();
        }
        return instance;
    }

    public static void Load(string sceneName, float fadeOutDuration = 0.11f, Action onBeforeActivate = null)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            return;
        }
        SceneTransition st = EnsureInstance();
        if (st.isTransitioning)
        {
            return;
        }
        st.StartCoroutine(st.LoadRoutine(sceneName, fadeOutDuration, 0.13f, onBeforeActivate));
    }

    private IEnumerator LoadRoutine(string sceneName, float fadeOutDuration, float fadeInDuration, Action onBeforeActivate)
    {
        EnsureFadeOverlay();
        isTransitioning = true;
        fadeImage.raycastTarget = true;

        try
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                Time.timeScale = 1f;
                InvokeSafely(onBeforeActivate);
                SceneManager.LoadScene(sceneName);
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
            InvokeSafely(onBeforeActivate);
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
        }
        finally
        {
            if (fadeImage != null)
            {
                fadeImage.color = new Color(0f, 0f, 0f, 0f);
                fadeImage.raycastTarget = false;
            }
            isTransitioning = false;
        }
    }

    private static void InvokeSafely(Action callback)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
    }
}
