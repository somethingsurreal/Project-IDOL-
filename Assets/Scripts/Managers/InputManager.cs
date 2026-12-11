using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    private PlayerInputActions playerInputActions;

    public Action OnHitNotePressed;

    private void Awake()
    {
        if (playerInputActions == null)
        {
            playerInputActions = new();

            playerInputActions.GameDefault.Enable();
        }
    }

    private void Start()
    {
        playerInputActions.GameDefault.HitNote.performed += HitNote_performed;
    }

    private void HitNote_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnHitNotePressed?.Invoke();
    }
}
