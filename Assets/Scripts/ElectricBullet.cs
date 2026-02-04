using UnityEngine;

public class ElectricBullet : MonoBehaviour
{
    private Vector3 _startPos;
    private Player _player;
    private float _shootPower = 5.5f;
    private Vector3 _direction;
    private void OnEnable()
    {
        _player = FindAnyObjectByType<Player>();
    }

    private void Update()
    {
        _direction = _player.transform.position - _startPos;
        transform.Translate(Time.deltaTime * _shootPower * _direction.normalized);
    }

    public void Init(BossGun bossGun)
    {
        _startPos = bossGun.transform.position;
    }
}