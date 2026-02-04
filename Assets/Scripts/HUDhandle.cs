using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDhandle : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject winMenu;
    public GameObject loseMenu;
    public GameObject playerHealth;
    public GameObject soundOn;
    public GameObject onScreenButtons;
    public GameObject coinUi;
    public Text coinText;
    private int _coin;
    private void Start()
    {
        GameManager.instance.GameStatusAction += MenuStatus;
        GameManager.instance.CoinAction += ChangeCoinText;
        _coin = PlayerPrefsManager.GetTotalCoins();
        coinText.text = _coin.ToString();
        CheckVolume();
    }

    private void MenuStatus(GameManager.GameStatus status)
    {
        switch (status)
        {
            case GameManager.GameStatus.InGame:
                pauseMenu.SetActive(false);
                winMenu.SetActive(false);
                loseMenu.SetActive(false);
                playerHealth.SetActive(true);
                coinUi.SetActive(true);
                break;
            case GameManager.GameStatus.InCutScene:
                pauseMenu.SetActive(false);
                winMenu.SetActive(false);
                loseMenu.SetActive(false);
                playerHealth.SetActive(false);
                onScreenButtons.SetActive(false);
                coinUi.SetActive(false);
                break;
            case GameManager.GameStatus.Pause:
                pauseMenu.SetActive(true);
                winMenu.SetActive(false);
                loseMenu.SetActive(false);
                playerHealth.SetActive(true);
                coinUi.SetActive(true);
                break;
            case GameManager.GameStatus.Win:
                pauseMenu.SetActive(false);
                winMenu.SetActive(true);
                loseMenu.SetActive(false);
                playerHealth.SetActive(false);
                coinUi.SetActive(true);
                break;
            case GameManager.GameStatus.Lose:
                pauseMenu.SetActive(false);
                winMenu.SetActive(false);
                loseMenu.SetActive(true);
                playerHealth.SetActive(false);
                coinUi.SetActive(true);
                break;
            case GameManager.GameStatus.MainMenu:
                break;
        }
    }

    public void ShowPauseMenu()
    {
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.Pause);
    }

    public void ContinueButton()
    {
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.InGame);
    }

    public void ResetButton()
    {
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.InGame);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenuButton()
    {
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.MainMenu);
        SceneManager.LoadScene(0);
    }

    public void NextStageButton()
    {
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    private void CheckVolume()
    {
        if (PlayerPrefsManager.GetVolume() == 0)
        {
            soundOn.SetActive(true);
        }
        else if (PlayerPrefsManager.GetVolume() == -80f)
        {
            soundOn.SetActive(false);
        }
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

    private void ChangeCoinText(int value)
    {
        _coin += value;
        coinText.text = _coin.ToString();
        PlayerPrefsManager.SaveCoin(_coin);
    }
}