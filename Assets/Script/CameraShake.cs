using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 defaultLocalPos;
    private Quaternion defaultLocalRot;
    private Coroutine shakeCoroutine;

    void Awake()
    {
        defaultLocalPos = transform.localPosition;
        defaultLocalRot = transform.localRotation;
    }

    void OnDisable()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }
        transform.localPosition = defaultLocalPos;
        transform.localRotation = defaultLocalRot;
    }

    public static void ShakeMain(float duration = 0.24f, float posMagnitude = 0.58f, float rotMagnitude = 7.0f)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            cam = FindObjectOfType<Camera>();
        }
        if (cam == null)
        {
            return;
        }

        CameraShake shaker = cam.GetComponent<CameraShake>();
        if (shaker == null)
        {
            shaker = cam.gameObject.AddComponent<CameraShake>();
        }
        shaker.TriggerShake(duration, posMagnitude, rotMagnitude);
    }

    public void TriggerShake(float duration = 0.24f, float posMagnitude = 0.58f, float rotMagnitude = 7.0f)
    {
        if (duration <= 0f)
        {
            return;
        }
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = defaultLocalPos;
            transform.localRotation = defaultLocalRot;
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, posMagnitude, rotMagnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float posMagnitude, float rotMagnitude)
    {
        float elapsed = 0f;
        float seedX = Random.Range(0f, 100f);
        float seedY = Random.Range(0f, 100f);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float damper = progress < 0.30f ? 1f : 1f - ((progress - 0.30f) / 0.70f);

            float waveX = Mathf.Sin(elapsed * 92f) * 0.55f + (Mathf.PerlinNoise(seedX, elapsed * 50f) * 2f - 1f) * 0.45f;
            float waveY = Mathf.Cos(elapsed * 84f) * 0.55f + (Mathf.PerlinNoise(seedY, elapsed * 50f) * 2f - 1f) * 0.45f;
            float joltX = waveX + Random.Range(-0.55f, 0.55f);
            float joltY = waveY + Random.Range(-0.55f, 0.55f);
            float joltZ = Random.Range(-1f, 1f);

            transform.localPosition = defaultLocalPos + new Vector3(joltX * posMagnitude * damper, joltY * posMagnitude * damper, 0f);
            transform.localRotation = defaultLocalRot * Quaternion.Euler(joltY * rotMagnitude * 0.45f * damper, 0f, joltZ * rotMagnitude * damper);

            yield return null;
        }

        transform.localPosition = defaultLocalPos;
        transform.localRotation = defaultLocalRot;
        shakeCoroutine = null;
    }
}
