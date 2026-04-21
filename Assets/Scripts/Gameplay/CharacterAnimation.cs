using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAnimation : MonoBehaviour
{
    [SerializeField] private string _speed = "Speed";
    [SerializeField] private string _verticalSpeed = "VerticalSpeed";
    [SerializeField] private string _jump = "Jump";
    [SerializeField] private string _doubleJump = "DoubleJump";
    [SerializeField] private string _isGrounded = "IsGrounded";
    [SerializeField] private string _hit = "Hit";

    [SerializeField] private Animator animator;
    [SerializeField] private Movement movement;

    private void Start()
    {
        movement.OnDoubleJumpEvent.AddListener(SetDoubleJumpParam);
        //movement.OnJumpEvent.AddListener(SetIsGroundedParam);
        //movement.OnLandEvent.AddListener(SetIsGroundedParam);
    }

    private void Update()
    {
        SetSpeedParam();
        SetVerticalSpeedParam();
        SetIsGroundedParam();
        // Тестирование получения удара
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger(_hit);
        }
    }

    public void SetSpeedParam()
    {
        animator.SetFloat(_speed, Mathf.Abs(movement.Velocity.x));
    }

    public void SetVerticalSpeedParam()
    {
        animator.SetFloat(_verticalSpeed, movement.Velocity.y);
    }

    public void SetJumpParam()
    {
        animator.SetTrigger(_jump);
    }

    public void SetDoubleJumpParam() 
    {
        animator.SetTrigger(_doubleJump);
    }

    public void SetIsGroundedParam()
    {
        animator.SetBool(_isGrounded, movement.IsGrounded);
    }
}
