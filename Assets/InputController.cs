using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// created an input manager for the new unity input system, work on this one please - L

// any bindings are to be created in the input manager window and worked on here if they're in regards to the player
public class InputController: MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput.OnFootActions onFoot;
    private PlayerInput.KeysActions keys;

    private PlayerMovement movement;

    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        keys = playerInput.Keys;
        movement = GetComponent<PlayerMovement>();
        onFoot.Jump.performed += ctx => movement.Jump();
        
    }
    private void FixedUpdate()
    {
        // make the player's CharacterController move using input from ProcessMove
        movement.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}
