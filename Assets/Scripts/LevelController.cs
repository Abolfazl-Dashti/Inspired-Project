using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class LevelController : MonoBehaviour
{
    public GameObject secondCamera;
    private bool _isSecondCameraOn;
    public UnityAction<bool> PlayerInZoneAction;
    public static LevelController instance;
    public Player player;
    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        PlayerInZoneAction += TurnOn;
    }

    private void TurnOn(bool state)
    {
        if (state)
        {
            StartCoroutine(TurnSecondCameraOn());
        }
    }
    
    private IEnumerator TurnSecondCameraOn()
    {
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.InCutScene);
        yield return new WaitForSeconds(5);
        secondCamera.SetActive(true);
        yield return new WaitForSeconds(3);
        secondCamera.SetActive(false);
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.InGame);
        GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.Fight);
    }
}