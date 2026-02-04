using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private void Start()
    {
        LevelController.instance.player.transform.position = PlayerPrefsManager.GetPosition();
    }
}