using Unity.Profiling;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    #region Variables
    public Rigidbody2D rb { get; private set; }
    public float speed = 5;
    public float jumpForce = 10;
    public float gravityScale = 1.5f;
    public float fastFallGravityMult = 2f;
    public float maxFastFallSpeed = 50f;
    public float jumpCutGravityMult = 1.5f;
    public float maxFallSpeed = 30f;
    public float coyoteTime = 0.3f;
    public float jumpingHangTimeThreshold = 0f;
    public float jumpInputBufferTime = 0.3f;

    //variables which control various actions
    public bool isFacingRight { get; private set; }
    public bool isJumping { get; private set; }

    //Timers
    public float lastOnGroundTime { get; private set; }

    //Jump
    private bool _isJumpCut;
    private bool _isJumpFalling;

    private Vector2 movementInput;
    public float lastPressedJumpTime { get; private set; }

    [Header("Checks")]
    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.49f, 0.03f);

    [Header("Layers & Tags")]
    [SerializeField] private LayerMask _groundLayer;
    #endregion

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetGravityScale(gravityScale);
        isFacingRight = true;
    }

    // Update is called once per frame
    void Update()
    {
        #region Timers
        lastOnGroundTime -= Time.deltaTime;
        lastPressedJumpTime -= Time.deltaTime;
        #endregion

        #region Input Handler
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
        //movementInput.Normalize();

        if (movementInput.x != 0)
        {
            CheckDirectionToFace(movementInput.x > 0);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnJumpInput();
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            OnJumpUpInput();
        }
        #endregion

        #region Collision Checks
        if (!isJumping)
        {
            //ground check
            if (Physics2D.OverlapBox(_groundCheckPoint.position, _groundCheckSize, 0, _groundLayer) && !isJumping)
            {
                lastOnGroundTime = coyoteTime;
            }
        }
        #endregion

        #region Jump Checks
        // at the height of our jump
        if (isJumping && rb.linearVelocity.y < 0)
        {
            isJumping = false;
        }

        if (lastOnGroundTime < 0 && !isJumping)
        {
            _isJumpCut = false;
            if (!isJumping) _isJumpFalling = false;
        }

        //jump
        if (CanJump() && lastPressedJumpTime > 0)
        {
            isJumping = true;
            _isJumpCut = false;
            _isJumpFalling = false;
            Jump();
        }
        #endregion

        #region Gravity
        if (rb.linearVelocity.y < 0 && movementInput.y < 0)
        {
            //increase gravity if holding down button
            SetGravityScale(gravityScale * fastFallGravityMult);
            //cap fall speed
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -maxFastFallSpeed));
        }
        else if (_isJumpCut)
        {
            //increase gravity if jump button released
            SetGravityScale(gravityScale * jumpCutGravityMult);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -maxFallSpeed));

        }
        else if (isJumping && Mathf.Abs(rb.linearVelocity.y) < jumpingHangTimeThreshold)
        {

        }
        #endregion
    }

    void FixedUpdate()
    {
        //rb.linearVelocity = new Vector2(movementInput.x * speed, rb.linearVelocity.y);
        Run(1);
    }

    #region Input Callbacks
    public void OnJumpInput()
    {
        lastPressedJumpTime = jumpInputBufferTime;
    }

    public void OnJumpUpInput()
    {
        if (CanJumpCut()) _isJumpCut = true;
    }
    #endregion

    public void SetGravityScale(float scale)
    {
        rb.gravityScale = scale;
    }

    //movement methods
    #region Run methods
    private void Run(float lerpAmount)
    {
        rb.AddForce(Vector2.right * speed * movementInput.x, ForceMode2D.Impulse);
    }

    private void Turn()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        isFacingRight = !isFacingRight;
    }
    #endregion

    #region Jump methods
    private void Jump()
    {
        lastPressedJumpTime = 0;
        lastOnGroundTime = 0;

        float force = jumpForce;
        // increase force applied if we are falling
        if (rb.linearVelocity.y < 0) force -= rb.linearVelocity.y;

        rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
    }
    #endregion

    #region Check methods
    public void CheckDirectionToFace(bool isMovingRight)
    {
        if (isMovingRight != isFacingRight)
            Turn();
    }

    private bool CanJump()
    {
        return lastOnGroundTime > 0 && !isJumping;
    }

    private bool CanJumpCut()
    {
        return isJumping && rb.linearVelocity.y > 0;
    }
    #endregion
}
