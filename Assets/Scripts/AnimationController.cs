using UnityEngine;

public class AnimationController : MonoBehaviour
{
    private Animator _animator;
    private LevelController _levelController;
    private void Start()
    {
        _animator = GetComponent<Animator>();
        _levelController = FindAnyObjectByType<LevelController>();
        _levelController.PlayerInZoneAction += CheckWarningAnimation;
    }

    private void CheckWarningAnimation(bool state)
    {
        if (state)
        {
            PlayAnimation();
        }
    }

    private void PlayAnimation()
    {
        _animator.SetTrigger("Warning");
    }
}