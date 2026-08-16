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
    public event Action ResetPressed;

    private void Awake()
    {
        globalMap = inputActions.FindActionMap("Global");

        reset = globalMap.FindAction("Reset");
    }

    private void OnEnable()
    {
        globalMap.Enable();
        reset.performed += OnReset;
    }

    private void OnDisable()
    {
        globalMap.Disable();
        reset.performed -= OnReset;
    }

    public void OnReset(InputAction.CallbackContext context)
    {
        ResetPressed?.Invoke();
    }
}
