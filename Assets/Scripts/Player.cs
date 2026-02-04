using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    // Player
    private Vector2 _playerDirection;
    private Rigidbody2D _playerRigidbody2D;
    [SerializeField] private float playerSpeed;
    [SerializeField] private float playerJumpPower;
    // for double jump
    private byte _jumpCount;
    // for player's sounds
    public AudioSource playerSound;
    public AudioClip[] playerAudioClips;
    
    private void Start()
    {
        _playerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (GameManager.instance.currentGameStatus != GameManager.GameStatus.InGame &&
            GameManager.instance.currentGameStatus != GameManager.GameStatus.Fight) return;
        if (Input.GetKey(KeyCode.D) || _isRightBtnTouched)
        {
            _playerDirection.x = playerSpeed;
            _playerDirection.y = 0;
            _playerRigidbody2D.AddForce(_playerDirection * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A) || _isLeftBtnTouched)
        {
            _playerDirection.x = -playerSpeed;
            _playerDirection.y = 0;
            _playerRigidbody2D.AddForce(_playerDirection * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _jumpCount++;
            if (_jumpCount < 2)
            {
                Jump();
            }
        }

        if (IsHittingGround())
        {
            _jumpCount = 0;
        }
        
        // یک خط دلخواه کشیده میشه ولی فقط توی scene قابل دیدنه.
        // Debug.DrawRay(transform.position, Vector3.down, Color.blue);
    }

    public void Jump()
    {
        _playerRigidbody2D.linearVelocityY = 0;
        playerSound.clip = playerAudioClips[Random.Range(0, playerAudioClips.Length)];
        playerSound.Play();
        _playerDirection.y = playerJumpPower;
        _playerDirection.x = 0;
        _playerRigidbody2D.AddForce(_playerDirection * Time.deltaTime, ForceMode2D.Impulse);
    }

    private bool IsHittingGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.85f, 1 << LayerMask.NameToLayer("Ground"));
        return hit;
    }

    private bool _isLeftBtnTouched;
    public void LeftBtnTouched(bool touch)
    {
        _isLeftBtnTouched = touch;
    }

    private bool _isRightBtnTouched;
    public void RightBtnTouched(bool touch)
    {
        _isRightBtnTouched = touch;
    }

    // به دکمه پرش روی صفحه متصل است
    public void Jumping()
    {
        _jumpCount++;
        if (_jumpCount < 2)
        {
            Jump();
        }
        if (IsHittingGround())
        {
            _jumpCount = 0;
        }
    }
}