using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [SerializeField] private InputActionReference _movementInput;
    [SerializeField] private InputActionReference _actionInput;
    [SerializeField] private InputActionReference _swapInput;

    [SerializeField] private Catcher _catcher;
    [SerializeField] private Fisher _fisher;


    private void OnEnable()
    {
        // Subscribe to events.
        _actionInput.action.performed += ActionPerformed;
        _swapInput.action.performed += SwapPerformed;
    }
    private void OnDisable()
    {
        // Unsubscribe from events.
        _actionInput.action.performed -= ActionPerformed;
        _swapInput.action.performed -= SwapPerformed;
    }

    private void Start()
    {
        if (Instance != null)
            Destroy(this);
        else
            Instance = this;
    }

    private void FixedUpdate()
    {
        // Called in FixedUpdate since it involves physics.
        float inputValue = GameManager.Instance.ActiveCharacter == PlayerCharacter.Catcher ? _movementInput.action.ReadValue<float>() : 0;
        _catcher.Move(inputValue);
        _catcher.Jump(GameManager.Instance.ActiveCharacter == PlayerCharacter.Catcher && _actionInput.action.IsPressed());
    }

    public void ActionPerformed(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.ActiveCharacter == PlayerCharacter.Fisher) _fisher.OnPlayerInput();
    }

    public void SwapPerformed(InputAction.CallbackContext context)
    {
        // Currently unused, for the second iteration build.
        // GameManager.Instance.TrySwapCharacter();
    }
}
