using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GlobalInputController : MonoBehaviour
{
    private InputController _inputController;

    public event Action<Vector2> Move;
    public event Action Attack;
    public event Action<int> StandChange;
    public event Action<int> SkillUse;

    private void OnEnable()
    {
        _inputController = new InputController();
        _inputController.Enable();
        _inputController.PlayerController.Move.performed += MovePerformed;
        _inputController.PlayerController.Move.canceled += MovePerformed;
        _inputController.PlayerController.Attack.performed += AttackPerformed;
        _inputController.PlayerController.Stand.performed += StandPerformed;
        _inputController.PlayerController.Skill.performed += SkillPerformed;
    }

    private void StandPerformed(InputAction.CallbackContext obj)
    {
        int standNumb = (int)obj.ReadValue<float>();
        StandChange?.Invoke(standNumb);
    }
    private void SkillPerformed(InputAction.CallbackContext obj)
    {
        int standNumb = (int)obj.ReadValue<float>();
        SkillUse?.Invoke(standNumb);
    }

    private void AttackPerformed(InputAction.CallbackContext obj)
    {
        Attack?.Invoke();
    }

    private void MovePerformed(InputAction.CallbackContext rotation)
    {
        Move?.Invoke(rotation.ReadValue<Vector2>());
    }

    private void OnDisable()
    {
        _inputController?.Disable();
    }
}
