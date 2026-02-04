using UnityEngine;
using UnityEngine.UI;

public class Map : MonoBehaviour
{
    public Button[] buttons;
    public Color lockedLevel;
    public Color unlockedLevel;
    public LoadLevel[] loadLevels;
    private void Start()
    {
        for (int i = 1; i < buttons.Length + 1; i++)
        {
            if (PlayerPrefsManager.GetLevel() >= i)
            {
                buttons[i - 1].enabled = true;
                buttons[i - 1].image.color = unlockedLevel;
            }
            else
            {
                buttons[i - 1].enabled = false;
                buttons[i - 1].image.color = lockedLevel;
            }

            loadLevels[i - 1].index = i;
        }
    }
}