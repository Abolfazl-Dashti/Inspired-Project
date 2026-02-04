using UnityEngine;

public class BossController : MonoBehaviour
{
    public Transform boss;
    public Transform leftPos, rightPos;
    private float _bossSpeed = 2.5f;
    private float _rotationSpeed = 300;
    private void FixedUpdate()
    {
        RayCasting();
    }

    private void RayCasting()
    {
        // Debug.DrawRay(boss.position, Vector3.left * 8.5f + new Vector3(0, -0.2f, 0), Color.white);

        if (Physics2D.Raycast(boss.position, Vector2.left, 8.6f, 1 << LayerMask.NameToLayer("Player")))
        {
            GoLeft();
        }
        if (Physics2D.Raycast(boss.position, Vector2.right, 8.6f, 1 << LayerMask.NameToLayer("Player")))
        {
            GoRight();
        }
    }

    private void GoLeft()
    {
        boss.position = Vector3.MoveTowards(boss.position, leftPos.position, _bossSpeed * Time.deltaTime);
        boss.transform.Rotate(_rotationSpeed * Time.deltaTime * Vector3.forward);
    }

    private void GoRight()
    {
        boss.position = Vector3.MoveTowards(boss.position, rightPos.position, _bossSpeed * Time.deltaTime);
        boss.transform.Rotate(_rotationSpeed * Time.deltaTime * Vector3.back);
    }
}