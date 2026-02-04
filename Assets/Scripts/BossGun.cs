using System.Collections;
using UnityEngine;

public class BossGun : MonoBehaviour
{
    public Transform bossPos;
    public ElectricBullet bulletPrefab;
    private GameObject _pooledObject;
    private float _timeToShoot = 2;
    private Player _player;
    private void Awake()
    {
        _pooledObject = Instantiate(bulletPrefab.gameObject);
        _pooledObject.SetActive(false);
    }

    private void OnEnable()
    {
        _player = FindAnyObjectByType<Player>();
    }

    private void Start()
    {
        StartCoroutine(Shoot());
    }

    private IEnumerator Shoot()
    {
        yield return new WaitForSeconds(_timeToShoot);
        if (Vector3.Distance(_player.transform.position, transform.position) > 1)
        {
            bulletPrefab.Init(this);
            _pooledObject.transform.position = bossPos.position;
            _pooledObject.SetActive(true);
        }
        StartCoroutine(Shoot());
    }
}