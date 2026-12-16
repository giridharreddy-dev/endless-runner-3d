using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private const string MutePrefKey = "SoundMuted";

    private static SoundManager instance;
    private static bool isMuted;
    private static bool initialized;
    private static readonly Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();

    private AudioSource audioSource;

    public static event Action<bool> OnMuteChanged;

    public static bool IsMuted
    {
        get
        {
            InitializeMuteState();
            return isMuted;
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        InitializeMuteState();
        EnsureAudioSource();
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private void EnsureAudioSource()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.mute = isMuted;
    }

    private static void InitializeMuteState()
    {
        if (initialized)
        {
            return;
        }
        initialized = true;
        try
        {
            isMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
        }
        catch (Exception)
        {
            isMuted = false;
        }
        AudioListener.volume = isMuted ? 0f : 1f;
    }

    private static SoundManager EnsureInstance()
    {
        InitializeMuteState();
        if (instance == null)
        {
            GameObject go = new GameObject("SoundManager");
            SoundManager sm = go.AddComponent<SoundManager>();
            if (instance == null)
            {
                instance = sm;
                DontDestroyOnLoad(go);
            }
        }
        instance.EnsureAudioSource();
        return instance;
    }

    public static void SetMuted(bool muted)
    {
        InitializeMuteState();
        isMuted = muted;
        try
        {
            PlayerPrefs.SetInt(MutePrefKey, isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }
        catch (Exception)
        {
            // Ignore storage errors in restricted WebGL browsing modes.
        }

        AudioListener.volume = isMuted ? 0f : 1f;
        if (instance != null && instance.audioSource != null)
        {
            instance.audioSource.mute = isMuted;
        }

        if (OnMuteChanged != null)
        {
            OnMuteChanged(isMuted);
        }
    }

    public static bool ToggleMute()
    {
        SetMuted(!IsMuted);
        if (!isMuted)
        {
            PlayResource("Audio/click");
        }
        return isMuted;
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        InitializeMuteState();
        if (isMuted || clip == null)
        {
            return;
        }
        EnsureInstance().audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public static void PlayResource(string resourcePath, float volume = 1f)
    {
        InitializeMuteState();
        if (isMuted || string.IsNullOrEmpty(resourcePath))
        {
            return;
        }
        AudioClip clip = LoadClip(null, resourcePath);
        Play(clip, volume);
    }

    public static AudioClip LoadClip(AudioClip assignedClip, string resourcePath)
    {
        if (assignedClip != null)
        {
            return assignedClip;
        }
        if (string.IsNullOrEmpty(resourcePath))
        {
            return null;
        }
        AudioClip cached;
        if (clipCache.TryGetValue(resourcePath, out cached) && cached != null)
        {
            return cached;
        }
        AudioClip loaded = Resources.Load<AudioClip>(resourcePath);
        if (loaded != null)
        {
            clipCache[resourcePath] = loaded;
        }
        return loaded;
    }
}
