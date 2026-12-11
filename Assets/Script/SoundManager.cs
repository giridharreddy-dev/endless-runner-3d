using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private const string MutePrefKey = "SoundMuted";

    private static SoundManager instance;
    private static bool isMuted;
    private static bool initialized;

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

    private static void InitializeMuteState()
    {
        if (initialized)
        {
            return;
        }
        initialized = true;
        isMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
        AudioListener.volume = isMuted ? 0f : 1f;
    }

    private static SoundManager EnsureInstance()
    {
        InitializeMuteState();
        if (instance == null)
        {
            GameObject go = new GameObject("SoundManager");
            instance = go.AddComponent<SoundManager>();
            instance.audioSource = go.AddComponent<AudioSource>();
            instance.audioSource.playOnAwake = false;
            instance.audioSource.spatialBlend = 0f;
            instance.audioSource.mute = isMuted;
            DontDestroyOnLoad(go);
        }
        return instance;
    }

    public static void SetMuted(bool muted)
    {
        InitializeMuteState();
        isMuted = muted;
        PlayerPrefs.SetInt(MutePrefKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();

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
        EnsureInstance().audioSource.PlayOneShot(clip, volume);
    }

    public static void PlayResource(string resourcePath, float volume = 1f)
    {
        InitializeMuteState();
        if (isMuted)
        {
            return;
        }
        AudioClip clip = Resources.Load<AudioClip>(resourcePath);
        Play(clip, volume);
    }

    public static AudioClip LoadClip(AudioClip assignedClip, string resourcePath)
    {
        if (assignedClip != null)
        {
            return assignedClip;
        }
        return Resources.Load<AudioClip>(resourcePath);
    }
}
