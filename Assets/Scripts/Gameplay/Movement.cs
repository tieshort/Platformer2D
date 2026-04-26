using UnityEngine;
using UnityEngine.Events;

public class Movement : MonoBehaviour
{
    public UnityEvent OnJumpEvent;
    public UnityEvent OnDoubleJumpEvent;
    public UnityEvent OnLandEvent;

    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _wallSlideSpeed = 5f;

    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckRadius = .2f;
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private Transform _wallCheck;
    [SerializeField] private float _wallCheckRadius = .5f;
    [SerializeField] private LayerMask _wallLayer;

    private Rigidbody2D _rb;

    public bool IsGrounded {  get; private set; }
    public Vector2 Velocity { get; private set; }
    public bool IsOnWall { get; private set; }

    private bool _doubleJumpAvailable;
    private bool _isFacingRight = true;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Velocity = _rb.linearVelocity;

        bool wasGrounded = IsGrounded;

        IsGrounded = Physics2D.OverlapCircle(
            _groundCheck.position, 
            _groundCheckRadius,
            _groundLayer) != null;

        if (!wasGrounded && IsGrounded)
        {
            _doubleJumpAvailable = false;
            OnLandEvent.Invoke();
        }

        IsOnWall = !IsGrounded && Physics2D.OverlapCircle(
            _wallCheck.position,
            _wallCheckRadius,
            _wallLayer) != null;

        if (IsOnWall && _rb.linearVelocityY < 0)
        {
            WallSlide();
        }
    }

    public void Move(float direction)
    {
        // Здесь перезаписывается скорость прыжка от стены
        _rb.linearVelocityX = direction * _moveSpeed;

        if ((direction < 0 && _isFacingRight) || (direction > 0 && !_isFacingRight))
        {
            FlipCharacter();
        }
    }

    public void WallSlide()
    {
        _rb.linearVelocityY = -_wallSlideSpeed;
    }

    public void Jump()
    {
        if (IsGrounded)
        {
            _doubleJumpAvailable = true;
            OnJumpEvent.Invoke();
        }
        else if (IsOnWall)
        {
            WallJump();
            return;
        }
        else if (_doubleJumpAvailable)
        {
            _doubleJumpAvailable = false;
            OnDoubleJumpEvent.Invoke();
        }
        else return;

        _rb.linearVelocityY = _jumpForce;
    }

    public void WallJump()
    {
        float direction = transform.localScale.x;
        _rb.linearVelocity = new Vector2(-direction * _jumpForce, _jumpForce);
        OnDoubleJumpEvent.Invoke();
    }

    private void FlipCharacter()
    {
        var scale = transform.localScale;
        transform.localScale = new Vector3(-scale.x, scale.y, scale.z);
        _isFacingRight = !_isFacingRight;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (_groundCheck != null) Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
        Gizmos.color = Color.cyan;
        if (_wallCheck != null) Gizmos.DrawWireSphere(_wallCheck.position, _wallCheckRadius);
    }
}
