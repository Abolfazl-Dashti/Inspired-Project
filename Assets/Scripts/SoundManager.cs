using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource mainAudioSource;
    public AudioClip[] clips;
    public AudioMixerGroup audioMixerGroup;
    public AudioSource effectAudioSource;
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        mainAudioSource.loop = true;
        GameManager.instance.GameStatusAction += ChangeVolume;
        ChangeSoundVolume(PlayerPrefsManager.GetVolume());
    }

    private void ChangeVolume(GameManager.GameStatus status)
    {
        switch (status)
        {
            case GameManager.GameStatus.InGame:
                mainAudioSource.clip = clips[1];
                mainAudioSource.Play();
                break;
            case GameManager.GameStatus.InCutScene:
                mainAudioSource.clip = clips[2];
                mainAudioSource.Play();
                break;
            case GameManager.GameStatus.Fight:
                mainAudioSource.clip = clips[3];
                mainAudioSource.Play();
                break;
            case GameManager.GameStatus.Pause:
                break;
            case GameManager.GameStatus.Win:
                mainAudioSource.clip = clips[5];
                mainAudioSource.loop = false;
                mainAudioSource.Play();
                break;
            case GameManager.GameStatus.Lose:
                mainAudioSource.clip = clips[6];
                mainAudioSource.loop = false;
                mainAudioSource.Play();
                break;
            case GameManager.GameStatus.MainMenu:
                mainAudioSource.clip = clips[0];
                mainAudioSource.Play();
                break;
        }
    }

    public void ChangeSoundVolume(float volume)
    {
        audioMixerGroup.audioMixer.SetFloat("Master", volume);
        PlayerPrefsManager.SaveVolume(volume);
    }

    public void PlaySound(AudioClip clip)
    {
        effectAudioSource.clip = clip;
        effectAudioSource.Play();
    }
}