using UnityEngine;

public class Hit : MonoBehaviour
{
    private Rigidbody2D _playerRigidbody2D;
    private Player _player;
    private PlayerHealth _playerHealth;
    private EnemyHealth _enemyHealth;
    private bool _isPlayerGoingDown;
    private void Start()
    {
        _playerRigidbody2D = GetComponent<Rigidbody2D>();
        _player = GetComponent<Player>();
        _playerHealth = FindAnyObjectByType<PlayerHealth>();
        _enemyHealth = FindAnyObjectByType<EnemyHealth>();
    }
     
    // using ContactPoint2D instead of linearVelocityY. 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            _player.Jump();
            foreach (ContactPoint2D contactPoint in collision.contacts)
            {
                if (contactPoint.normal.y > 0.5f)
                {
                    _enemyHealth.ChangeHealth(0.20f);
                }
                else
                {
                    _playerHealth.ChangeHealth(1);
                }
            }
        }
    }
}