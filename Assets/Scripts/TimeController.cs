using UnityEngine;

public class TimeController : MonoBehaviour
{
    private void Start()
    {
        GameManager.instance.GameStatusAction += CheckTime;
    }

    private void CheckTime(GameManager.GameStatus status)
    {
        switch (status)
        {
            case GameManager.GameStatus.InGame:
            case GameManager.GameStatus.InCutScene:
            case GameManager.GameStatus.MainMenu:
                Time.timeScale = 1;
                break;
            
            case GameManager.GameStatus.Pause:
            case GameManager.GameStatus.Win:
            case GameManager.GameStatus.Lose:
                Time.timeScale = 0;
                break;
        }
    }
}