using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    [SerializeField] private string _speedParamName = "Speed";
    [SerializeField] private string _verticalSpeedParamName = "VerticalSpeed";
    [SerializeField] private string _doubleJumpParamName = "DoubleJump";

    [SerializeField] private Animator animator;
    [SerializeField] private Movement movement;

    private void Start()
    {
        movement.OnDoubleJumpEvent.AddListener(SetDoubleJumpParam);
    }

    private void Update()
    {
        SetSpeedParam();
        SetVerticalSpeedParam();
    }

    public void SetSpeedParam()
    {
        animator.SetFloat(_speedParamName, Mathf.Abs(movement.Velocity.x));
    }

    public void SetVerticalSpeedParam()
    {
        animator.SetFloat(_verticalSpeedParamName, movement.Velocity.y);
    }

    public void SetDoubleJumpParam() 
    {
        animator.SetTrigger(_doubleJumpParamName);
    }
}
