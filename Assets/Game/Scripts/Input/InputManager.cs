using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance {get; private set;}

    public event Action OnThrow;

    private GameInputActions _gameInputActions;
    private InputAction _walkAction;
    private InputAction _throwAction;

    public Vector2 MoveInput {get; private set;}

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }        

        _gameInputActions = new GameInputActions();
        _walkAction = _gameInputActions.Player.Walk;    
        _throwAction = _gameInputActions.Player.Throw;    
        _gameInputActions.Enable();
    }

    private void OnEnable()
    {
        _walkAction.performed += OnWalkPerformed;        
        _walkAction.canceled += OnWalkCanceled;
        _throwAction.performed += OnThrowPerformed;
    }

    private void OnDisable()
    {
        _gameInputActions.Player.Disable();
    }

    private void OnDestroy()
    {
        if (Instance != null)
        {
            Instance = null;
        }

        _gameInputActions.Dispose();
    }

    private void OnWalkPerformed(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
        Debug.Log(context.ReadValue<Vector2>());
    }

    private void OnWalkCanceled (InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero;
    }

    public void OnThrowPerformed(InputAction.CallbackContext context)
    {
        OnThrow?.Invoke();
    }
}
