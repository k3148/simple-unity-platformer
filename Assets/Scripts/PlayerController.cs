using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header( "Movement parameters")]
    [Range(0.01f, 20.0f)] [SerializeField] private float moveSpeed = 0.1f;
    [Range(0.01f, 20.0f)] [SerializeField] private float jumpForce = 6.0f;
    //[Space( 10 )]

    private Rigidbody2D rigidBody;
    private Animator animator;
    private bool isRunning = false;
    private bool isFacingRight = true;

    [SerializeField] private LayerMask groundLayer;
    const float rayLength = 0.22f;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    void Start()
    {
        
    }
    void Update()
    {
        isRunning = false;
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        Debug.DrawRay(transform.position, rayLength * Vector3.down, Color.white, 0.2f, false);
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            transform.Translate(moveSpeed * Time.deltaTime, 0.0f, 0.0f, Space.World);
            isRunning = true;
            if (!isFacingRight)
            {
                FlipX();
            }
        }
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            transform.Translate(-moveSpeed * Time.deltaTime, 0.0f, 0.0f, Space.World);
            isRunning = true;
            if (isFacingRight)
            {
                FlipX();
            }
        }
        animator.SetBool("isGrounded", IsGrounded());
        animator.SetBool("isRunning", isRunning);
    }

    bool IsGrounded()
    {
        return Physics2D.Raycast(this.transform.position, Vector2.down, rayLength, groundLayer.value);
    }

    void Jump()
    {
        if (IsGrounded())
        {
            rigidBody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            //Debug.Log("jumping");
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("LevelExit"))
        {
            Debug.Log("Game over");
        }
        if (col.CompareTag("LevelFall"))
        {
            Debug.Log("Fell out");
        }
        if (col.CompareTag("Bonus"))
        {
            Debug.Log("Bonus");
            col.gameObject.SetActive(false);
        }
    }

    private void FlipX()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

}

