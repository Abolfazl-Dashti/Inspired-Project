using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadLevel : MonoBehaviour
{
    public int index;
    public void LoadScene()
    {
        SceneManager.LoadScene(index);
    }
}