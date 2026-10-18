using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;


//Helper class for the Global inputs that the game needs access to basically the whole time, for now
public class GlobalInput : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private InputActionAsset inputActions;
    private InputActionMap globalMap;

    private InputAction reset;
    private InputAction pause;
    public event Action ResetPressed;
    public event Action PausePressed;

    private void Awake()
    {
        globalMap = inputActions.FindActionMap("Global");

        reset = globalMap.FindAction("Reset");
        pause = globalMap.FindAction("Pause");
    }

    private void OnEnable()
    {
        globalMap.Enable();
        reset.performed += OnReset;
        pause.performed += OnPause;
    }

    private void OnDisable()
    {
        globalMap.Disable();
        reset.performed -= OnReset;
        pause.performed -= OnPause;
    }

    public void OnReset(InputAction.CallbackContext context)
    {
        ResetPressed?.Invoke();
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        PausePressed?.Invoke();
    }
}
