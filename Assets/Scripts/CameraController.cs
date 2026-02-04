using UnityEngine;

public class CameraController : MonoBehaviour
{
    // player
    public Transform player;
    public float moveSpeed = 5.5f;

    // camera
    private Camera _mainCamera;
    private Vector3 _cameraEdge;
    private Vector3 _cameraOffset = new Vector3(0, 0, -10);
    private float _xPos;
    private float _yPos;

    // Bound
    public BoxCollider2D cameraBound;
    private float _topBound;
    private float _bottomBound;
    private float _leftBound;
    private float _rightBound;

    // parallel
    public Transform foreground;
    [Range(-2, 2)] public float foregroundRange;
    public Transform midground;
    [Range(-2, 2)] public float midgroundRange;
    private void Start()
    {
        _mainCamera = Camera.main;
        // size between right & left edge of camera.(4*16 / 9)
        _cameraEdge = new Vector3(_mainCamera.orthographicSize * Screen.width / Screen.height, _mainCamera.orthographicSize, 0);
        _topBound = cameraBound.bounds.max.y;
        _bottomBound = cameraBound.bounds.min.y;
        _leftBound = cameraBound.bounds.min.x;
        _rightBound = cameraBound.bounds.max.x;
    }

    private void Update()
    {
        CameraMovement();
        CameraParallel();
    }

    private void CameraMovement()
    {
        // left, right
        if (player.position.x > transform.position.x && transform.position.x + (_cameraEdge.x / 2) < _rightBound)
        {
            _xPos = player.position.x;
        }
        else if (player.position.x < transform.position.x && transform.position.x - (_cameraEdge.x / 2) > _leftBound)
        {
            _xPos = player.position.x;
        }

        // top, bottom
        if (player.position.y > transform.position.y && transform.position.y + (_cameraEdge.y / 2) < _topBound)
        {
            _yPos = player.position.y;
        }
        else if (player.position.y < transform.position.y && transform.position.y - (_cameraEdge.y / 2) > _bottomBound)
        {
            _yPos = player.position.y;
        }
        
        transform.position = Vector3.Lerp(transform.position, new Vector3(_xPos, _yPos) + _cameraOffset, Time.deltaTime * moveSpeed);
    }

    private void CameraParallel()
    {
        var cameraPos = transform.position;
        foreground.position = new Vector3(cameraPos.x * foregroundRange, foreground.position.y);
        midground.position = new Vector3(cameraPos.x * midgroundRange, midground.position.y);
    }
}