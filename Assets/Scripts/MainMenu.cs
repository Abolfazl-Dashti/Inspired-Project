// using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenu, map;
    public GameObject soundOn;
    public Button playBtn;
    private void Start()
    {
        CheckVolume();
        playBtn.onClick.AddListener(GoToMap);
    }

    private void GoToMap()
    {
        playBtn.animator.GetBehaviour<WaitToPlay>().OnStateExit(playBtn.animator, new AnimatorStateInfo(), 1);
        playBtn.animator.GetBehaviour<WaitToPlay>().ExitAction += JellyAnimation;
    }

    private void JellyAnimation()
    {
        mainMenu.SetActive(false);
        map.SetActive(true);
    }

    public void GoToMainMenu()
    {
        map.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
        // باعث میشود در محیط یونیتی خروج از برنامه حس شود.
        // EditorApplication.isPlaying = false;
    }

    public void ChangeSoundButton()
    {
        if (soundOn.activeSelf)
        {
            soundOn.SetActive(false);
            SoundManager.instance.ChangeSoundVolume(-80f);
        }
        else
        {
            soundOn.SetActive(true);
            SoundManager.instance.ChangeSoundVolume(0f);
        }
    }

    private void CheckVolume()
    {
        if (PlayerPrefsManager.GetVolume() == 0)
        {
            soundOn.SetActive(true);
        }
        if (PlayerPrefsManager.GetVolume() == -80f)
        {
            soundOn.SetActive(false);
        }
    }
}