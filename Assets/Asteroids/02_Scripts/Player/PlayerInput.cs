using System;
using UnityEngine;
using UnityEngine.InputSystem;

//Helper class for player inputs for new Input System
public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    private InputActionAsset inputActions; //For the input actions map asset
    private InputActionMap plMap;

    private InputAction move;
    private InputAction look;
    private InputAction fire;
    private InputAction reset;

    public Vector2 Move => move.ReadValue<Vector2>(); //Lambda method to store read value of a vector2 into the move variable
    public Vector2 Look => look.ReadValue<Vector2>();

    private void Awake()
    {
        plMap = inputActions.FindActionMap("Player"); //Find action map attached to player GameObj

        move = plMap.FindAction("Move");
        look = plMap.FindAction("Look");
        fire = plMap.FindAction("Fire");
    }

    private void OnEnable()
    {
        plMap.Enable(); //Enables input actions

        fire.performed += OnFire; //Subscribe OnFire method to fire's performed event, Onfire will be called when fire
                                  //input is performed
    }

    private void OnDisable()
    {
        plMap.Disable();

        fire.performed -= OnFire;
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        Debug.Log("Player fired");
    }
}
