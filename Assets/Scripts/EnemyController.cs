using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Range(0.01f, 20.0f)] [SerializeField] private float moveSpeed = 0.1f;
    [SerializeField] private float moveRange = 1.0f;

    private bool isFacingRight = false;
    private Animator animator;
    float startPositionX;
    bool isMovingRight = false;

    private void Awake()
    {
        //rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        startPositionX = this.transform.position.x;
    }
    private void FlipX()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    void MoveRight()
    {
        transform.Translate(moveSpeed * Time.deltaTime, 0.0f, 0.0f, Space.World);
    }

    void MoveLeft()
    {
        transform.Translate(-moveSpeed * Time.deltaTime, 0.0f, 0.0f, Space.World);
    }

    private void Update()
    {
        if (isMovingRight)
        {
            if(this.transform.position.x < startPositionX + moveRange)
            {
                MoveRight();
            }
            else
            {
                MoveLeft();
                isMovingRight = false;
                FlipX();
            }
        }
        else
        {
            if(this.transform.position.x > startPositionX - moveRange)
            {
                MoveLeft();
            }
            else
            {
                MoveRight();
                isMovingRight = true;
                FlipX();
            }
        }
    }
}
