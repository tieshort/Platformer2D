using UnityEngine;
using UnityEngine.Events;

public class Movement : MonoBehaviour
{
    public UnityEvent OnJumpEvent;
    public UnityEvent OnDoubleJumpEvent;
    public UnityEvent OnLandEvent;

    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rb;

    public bool IsGrounded {  get; private set; }
    public Vector2 Velocity { get; private set; }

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
    }

    public void Move(float direction)
    {
        _rb.linearVelocityX = direction * _moveSpeed;

        if ((direction < 0 && _isFacingRight) || (direction > 0 && !_isFacingRight))
        {
            FlipCharacter();
        }
    }

    public void Jump()
    {
        if (IsGrounded)
        {
            _doubleJumpAvailable = true;
            OnJumpEvent.Invoke();
        }
        else if (_doubleJumpAvailable)
        {
            _doubleJumpAvailable = false;
            OnDoubleJumpEvent.Invoke();
        }
        else return;

        _rb.linearVelocityY = _jumpForce;
    }

    private void FlipCharacter()
    {
        var scale = transform.localScale;
        transform.localScale = new Vector3(-scale.x, scale.y, scale.z);
        _isFacingRight = !_isFacingRight;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
    }
}
