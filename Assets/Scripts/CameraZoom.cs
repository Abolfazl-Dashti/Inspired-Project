using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public float firstZoom;
    public float secondZoom;
    private Camera _camera;
    private LevelController _levelController;
    private bool _isPlayerInZone;
    private void Start()
    {
        _camera = GetComponent<Camera>();
        _levelController = FindAnyObjectByType<LevelController>();
        _levelController.PlayerInZoneAction += PlayerInZone;
    }

    private void Update()
    {
        Zoom();
    }

    private void PlayerInZone(bool state)
    {
        _isPlayerInZone = state;
    }

    private void Zoom()
    {
        if (_isPlayerInZone)
        {
            _camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, firstZoom, Time.deltaTime);
        }
        else
        {
            _camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, secondZoom, Time.deltaTime);
        }
    }
}