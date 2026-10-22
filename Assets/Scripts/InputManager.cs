using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _movementInput;
    [SerializeField] private InputActionReference _actionInput;

    [SerializeField] private Catcher _catcher;


    private void OnEnable()
    {
        _actionInput.action.performed += Interact;
    }
    private void OnDisable()
    {
        _actionInput.action.performed -= Interact;
    }

    private void FixedUpdate()
    {
        _catcher.Move(_movementInput.action.ReadValue<float>());
    }

    public void Interact(InputAction.CallbackContext context)
    {
        GameManager.Instance.SpawnObjects();
    }
}
