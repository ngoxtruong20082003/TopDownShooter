using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance{get; private set;}

    [Header("Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource bgmSource;

    [Header("SFX Clips")]
    public AudioClip gunShoot;    
    public AudioClip playerDie;
    public AudioClip coinPickup;
    public AudioClip gemPickup;
    public AudioClip gunPickup;

    [Header("BGM Clips")]
    public AudioClip menuMusic;
    public AudioClip dungeonMusic;
    public AudioClip bossMusic;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if(clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlayBgm(AudioClip clip)
    {
        if(bgmSource == null || clip == null) return;
        if(bgmSource.clip == clip && bgmSource.isPlaying) return;
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void StopBgm() => bgmSource?.Stop();

    public void SetSfxVolume(float v)
    {
        if(sfxSource != null)
            sfxSource.volume = Mathf.Clamp01(v);
    }

     public void SetBgmVolume(float v)
    {
        if(bgmSource != null)
            bgmSource.volume = Mathf.Clamp01(v);
    }
}
