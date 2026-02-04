using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public Image enemyBlood;
    private float _enemyHealthBar;
    public Transform enemyHealthBarCanvas;
    public Transform enemy;
    private Vector3 _healthBarOffset = new Vector3(0, 0.71f, 0);
    public EnemyAnimation enemyAnimation;
    public AudioSource enemyAudioSource;
    private void Start()
    {
        _enemyHealthBar = 1f;
    }

    private void Update()
    {
        enemyHealthBarCanvas.position = enemy.position + _healthBarOffset;
    }

    public void ChangeHealth(float value)
    {
        _enemyHealthBar -= value;
        enemyBlood.fillAmount = _enemyHealthBar;
        if (_enemyHealthBar <= 0)
        {
            if (enemyAnimation)
            {
                enemyAnimation.ShowEnemyAnimation();
            }
            if (enemyAudioSource)
            {
                enemyAudioSource.Play();
            }
            GameManager.instance.GameStatusAction.Invoke(GameManager.GameStatus.Win);
        }
    }
}