using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform enemy;
    public Transform leftPointPos, rightPointPos;
    public float moveSpeed;
    private short _rotationSpeed = 300;
    private Vector3 _currentTarget;
    private bool _isEnemyGoingLeft = true;
    private void Start()
    {
        _currentTarget = leftPointPos.position;
    }

    private void Update()
    {
        if (enemy.position == leftPointPos.position)
        {
            _currentTarget = rightPointPos.position;
            _isEnemyGoingLeft = false;
        }
        if (enemy.position == rightPointPos.position)
        {
            _currentTarget = leftPointPos.position;
            _isEnemyGoingLeft = true;
        }

        Move();
        Rotation();
    }

    private void Move()
    {
        enemy.position = Vector3.MoveTowards(enemy.position, _currentTarget, Time.deltaTime * moveSpeed);
    }

    private void Rotation()
    {
        if (_isEnemyGoingLeft)
        {
            enemy.transform.Rotate(new Vector3(0, 0, _rotationSpeed * Time.deltaTime));
        }
        else
        {
            enemy.transform.Rotate(new Vector3(0, 0, -_rotationSpeed * Time.deltaTime));
        }
    }
}