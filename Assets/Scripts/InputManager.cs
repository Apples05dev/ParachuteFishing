using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    private PlayerInput _playerInput;
    private InputAction _movementInput;

    [SerializeField] private Catcher _catcher;

    private void Start()
    {
        _playerInput = GetComponent<PlayerInput>();
        _movementInput = _playerInput.actions.FindAction("Move");
    }

    private void FixedUpdate()
    {
        _catcher.Move(_movementInput.ReadValue<float>());
    }
}
