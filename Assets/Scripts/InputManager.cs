using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _movementInput;
    [SerializeField] private InputActionReference _actionInput;

    [SerializeField] private Catcher _catcher;
    [SerializeField] private Fisher _fisher;


    private void OnEnable()
    {
        // Subscribe to events.
        _actionInput.action.performed += Action;
    }
    private void OnDisable()
    {
        // Unsubscribe from events.
        _actionInput.action.performed -= Action;
    }

    private void FixedUpdate()
    {
        // Called in FixedUpdate since it involves physics.
        _catcher.Move(_movementInput.action.ReadValue<float>());
    }

    public void Action(InputAction.CallbackContext context)
    {
        _fisher.OnPlayerInput();
    }
}
