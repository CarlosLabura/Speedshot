using System;
using UnityEngine;
[Serializable]
public struct OneShotSound
{
    public AudioClip Audio;
    public float Volume;
}
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public Action OnFadeFinish;

    // Internal Variables
    private bool FadeOutActive = false;

    // Components Needed;
    private AudioSource AudioSource;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {   
            Debug.Log($"Destoying Script on {name}");
            Destroy(gameObject);
        }

        AudioSource = GetComponent<AudioSource>();
    }
    public void PlaySound(AudioClip Audio, float Volume = 1)
    {
        AudioSource.PlayOneShot(Audio, Volume);
    }
    public void PlaySound(OneShotSound Audio)
    {
        AudioSource.PlayOneShot(Audio.Audio, Audio.Volume);
    }
    public void StartSong()
    {
        AudioSource.Play();
    }
    public void PauseSong()
    {
        AudioSource.Pause();
    }
    public void StopSong()
    {
        AudioSource.Stop();
    }
    public AudioSource Get()
    {
        return AudioSource;
    }
    public void SongVolume(float Value)
    {
        AudioSource.volume = Value;
    }
    public float SongVolume()
    {
        return AudioSource.volume;
    }
    public void FadeOut()
    {
        if (FadeOutActive)
            return;

        FadeOutActive = true;
    }
    private void Update()
    {
        if (FadeOutActive)
            if (AudioSource.volume > 0)
                AudioSource.volume -= Time.deltaTime;
            else {
                OnFadeFinish?.Invoke();
                FadeOutActive = false;
            }
    }
}
