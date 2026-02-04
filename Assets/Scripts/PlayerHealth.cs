using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameObject[] fullHearts;
    public sbyte fullHeartCount;
    private void Start()
    {
        fullHeartCount = 3;
    }

    public void ChangeHealth(sbyte value)
    {
        fullHeartCount -= value;

        switch (fullHeartCount)
        {
            case 3:
                fullHearts[0].SetActive(true);
                fullHearts[1].SetActive(true);
                fullHearts[2].SetActive(true);
                break;
            case 2:
                fullHearts[0].SetActive(true);
                fullHearts[1].SetActive(true);
                fullHearts[2].SetActive(false);
                break;
            case 1:
                fullHearts[0].SetActive(true);
                fullHearts[1].SetActive(false);
                fullHearts[2].SetActive(false);
                break;
            case 0:
                fullHearts[0].SetActive(false);
                fullHearts[1].SetActive(false);
                fullHearts[2].SetActive(false);
                GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.Lose);
                break;
        }
    }
}