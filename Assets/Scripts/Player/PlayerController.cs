using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    public PlayerView PlayerView
    {
        get => default;
        set
        {
        }
    }

    public PlayerModel PlayerModel
    {
        get => default;
        set
        {
        }
    }

    private PlayerModel model;
    [SerializeField] private PlayerView view;

    void Start()
    {
        model = new PlayerModel();
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 inputVector = Vector2.zero;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            inputVector.y += 1;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            inputVector.y -= 1;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            inputVector.x += 1;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            inputVector.x -= 1;

        inputVector = inputVector.normalized;

        view.rb.linearVelocity = new Vector2(inputVector.x * model.speed, inputVector.y * model.speed);

        if (inputVector.magnitude > model.minSpeed)
            model.lastDirection = inputVector;
    }
}
