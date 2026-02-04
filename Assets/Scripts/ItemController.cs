using UnityEngine;

public class ItemController : MonoBehaviour
{
    private PlayerHealth _playerHealth;
    public sbyte value;
    public AudioClip itemSound;
    private void Start()
    {
        _playerHealth = FindAnyObjectByType<PlayerHealth>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform.CompareTag("Player") && _playerHealth.fullHeartCount < 3 && value == -1)
        {
            SoundManager.instance.PlaySound(itemSound);
            _playerHealth.ChangeHealth(value);
            gameObject.SetActive(false);
        }
        else if (other.transform.CompareTag("Player") && _playerHealth.fullHeartCount <= 3 && value == 1)
        {
            SoundManager.instance.PlaySound(itemSound);
            _playerHealth.ChangeHealth(value);
            gameObject.SetActive(false);
        }
        else if (other.transform.CompareTag("Player") && value == 2)
        {
            GameManager.instance.CoinAction.Invoke(value);
            SoundManager.instance.PlaySound(itemSound);
            gameObject.SetActive(false);
        }
        else if (other.transform.CompareTag("Player"))
        {
            PlayerPrefsManager.SavePosition(transform.position);
        }
    }
}