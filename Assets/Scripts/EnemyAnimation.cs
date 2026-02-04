using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private Animator _enemyDeathAnimation;
    private void Start()
    {
        _enemyDeathAnimation = GetComponent<Animator>();
    }

    public void ShowEnemyAnimation()
    {
        _enemyDeathAnimation.SetTrigger("Death");
    }

    public void TurnOffGameObject()
    {
        transform.parent.gameObject.SetActive(false);
    }
}