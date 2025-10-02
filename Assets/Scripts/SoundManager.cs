using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] soundFX;
    [SerializeField] private AudioClip[] music;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    public float soundVolume = 100f;
    public float musicVolume = 100f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ConfirmChanges()
    {
        soundVolume = soundSlider.value;
        musicVolume = musicSlider.value;
    }

    public void ResetSliders()
    {
        soundSlider.value = 100;
        soundVolume = soundSlider.value;
        musicSlider.value = 100;
        musicVolume = musicSlider.value;
    }

    public void ReturnValues()
    {
        soundSlider.value = soundVolume;
        musicSlider.value = musicVolume;
    }

    public void PlaySFX(int index)
    {
        sfxSource.clip = soundFX[index];
        musicSource.volume = soundVolume / 100;
        sfxSource.Play();
    }

    public void PlayMusic(int index)
    {
        musicSource.clip = music[index];
        musicSource.volume = musicVolume / 100;
        musicSource.Play();
    }

    public float GetSoundValue()
    {
        return soundSlider.value;
    }
    
    public float GetMusicValue()
    {
        return musicSlider.value;
    }
}
