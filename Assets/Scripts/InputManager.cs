using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [SerializeField] private InputActionReference _movementInput;
    [SerializeField] private InputActionReference _actionInput;

    [SerializeField] private Catcher _catcher;
    [SerializeField] private Fisher _fisher;


    private void OnEnable()
    {
        // Subscribe to events.
        _actionInput.action.performed += ActionPerformed;
    }
    private void OnDisable()
    {
        // Unsubscribe from events.
        _actionInput.action.performed -= ActionPerformed;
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
        _catcher.Move(_movementInput.action.ReadValue<float>());
        _catcher.Jump(_actionInput.action.IsPressed());
    }

    public void ActionPerformed(InputAction.CallbackContext context)
    {
        _fisher.OnPlayerInput();
    }
}
