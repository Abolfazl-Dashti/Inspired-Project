using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private void Awake()
    {
        instance = this;
    }

    public enum GameStatus
    {
        InGame,
        InCutScene,
        Pause,
        Lose,
        Win,
        MainMenu,
        Fight
    }
    
    public UnityAction<GameStatus> GameStatusAction;
    public GameStatus currentGameStatus;
    public UnityAction<int> CoinAction;
    
    private void Start()
    {
        GameStatusAction += ChangeStatus;
    }

    private void ChangeStatus(GameStatus status)
    {
        currentGameStatus = status;
    }
}