using InputSystem;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Movement))]
public class PlayerController : MonoBehaviour
{
    private Movement movement;
    private PlatformerInput input;

    private InputAction MoveAction;
    private InputAction JumpAction;

    private Vector2 move;
    private bool jump;

    private void Awake()
    {
        movement = GetComponent<Movement>();

        input = new();
        

        MoveAction = input.Player.Move;
        JumpAction = input.Player.Jump;
    }

    private void Update()
    {
        ReadInput();

        if (move.x != 0) movement.Move(move.x);

        if (jump)
        {
            movement.Jump();
        }
    }

    private void ReadInput()
    {
        move = MoveAction.ReadValue<Vector2>();
        jump = JumpAction.WasPressedThisFrame();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }
}
