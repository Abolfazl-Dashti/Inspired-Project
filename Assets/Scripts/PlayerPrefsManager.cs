using UnityEngine;

public class PlayerPrefsManager : MonoBehaviour
{
    private const string TotalCoins = "totalCoins";
    private const string VolumeKey = "volume";
    private const string PositionXKey = "positionX";
    private const string PositionYKey = "positionY";
    private const string LevelKey = "level";
    
    //  Saving Coins
    public static void SaveCoin(int value)
    {
        PlayerPrefs.SetInt(TotalCoins, value);
    }

    public static int GetTotalCoins()
    {
        return PlayerPrefs.GetInt(TotalCoins);
    }

    // Saving Volume
    public static void SaveVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    public static float GetVolume()
    {
        return PlayerPrefs.GetFloat(VolumeKey, 0);
    }
    
    // Saving Player Position
    public static void SavePosition(Vector3 position)
    {
        PlayerPrefs.SetFloat(PositionXKey, position.x);
        PlayerPrefs.SetFloat(PositionYKey, position.y);
    }

    public static Vector3 GetPosition()
    {
        var xPos = PlayerPrefs.GetFloat(PositionXKey);
        var yPos = PlayerPrefs.GetFloat(PositionYKey);
        return new Vector3(xPos, yPos, 0);
    }
    
    // Saving Level
    public static void SaveLevel(int levelIndex)
    {
        PlayerPrefs.SetInt(LevelKey, levelIndex);
    }

    public static int GetLevel()
    {
        return PlayerPrefs.GetInt(LevelKey, 1);
    }
}