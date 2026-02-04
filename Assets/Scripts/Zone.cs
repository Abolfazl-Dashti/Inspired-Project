using UnityEngine;

public class Zone : MonoBehaviour
{
    private LevelController _levelController;
    private bool _isPlayerInZone;
    private void Start()
    {
        _levelController = FindAnyObjectByType<LevelController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isPlayerInZone == false)
        {
            if (collision.transform.CompareTag("Player"))
            {
                _levelController.PlayerInZoneAction.Invoke(true);
            }
            _isPlayerInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            _levelController.PlayerInZoneAction.Invoke(false);
        }
    }
}