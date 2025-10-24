using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// 플레이어 입력만 담당하는 컴포넌트
/// 입력을 받아서 UnityEvent로 전달
/// </summary>
public class PlayerInputHandler : MonoBehaviour
{
    [Header("Input Events")]
    public UnityEvent<Vector2> OnMoveInput;
    public UnityEvent OnJumpInput;
    public UnityEvent OnAttackInput;

    // [Header("Primary Attack Input (/ Key)")]
    public UnityEvent OnPrimaryAttackPressed;
    public UnityEvent OnPrimaryAttackHeld;
    public UnityEvent OnPrimaryAttackReleased;

    // [Header("Secondary Attack Input (Left Mouse)")]
    public UnityEvent OnSecondaryAttackPressed;
    public UnityEvent OnSecondaryAttackHeld;
    public UnityEvent OnSecondaryAttackReleased;

    // [Header("Interaction Input (E Key)")]
    public UnityEvent OnInteractPressed;

    private Vector2 currentMoveInput;
    private bool isPrimaryAttacking = false;
    private bool isSecondaryAttacking = false;

    void Update()
    {
        HandleMovementInput();
        HandleJumpInput();
        HandlePrimaryAttackInput();
        HandleSecondaryAttackInput();
        HandleInteractionInput();
    }

    private void HandleMovementInput()
    {
        currentMoveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed) currentMoveInput.x = -1f;
            if (Keyboard.current.dKey.isPressed) currentMoveInput.x = 1f;
            if (Keyboard.current.sKey.isPressed) currentMoveInput.y = -1f;
            if (Keyboard.current.wKey.isPressed) currentMoveInput.y = 1f;

            // 대각선 이동 시 속도 정규화
            if (currentMoveInput.magnitude > 1f)
            {
                currentMoveInput = currentMoveInput.normalized;
            }
        }

        // 매 프레임 이동 입력 전달
        OnMoveInput?.Invoke(currentMoveInput);
    }

    private void HandleJumpInput()
    {
        if (Keyboard.current == null) return;

        // 점프 입력 (스페이스바)
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            OnJumpInput?.Invoke();
        }

        // 공격 입력 (/ 키)
        if (Keyboard.current.slashKey.wasPressedThisFrame)
        {
            OnAttackInput?.Invoke();
        }
    }

    private void HandlePrimaryAttackInput()
    {
        if (Keyboard.current == null) return;

        // / 키 누르는 순간
        if (Keyboard.current.slashKey.wasPressedThisFrame)
        {
            isPrimaryAttacking = true;
            OnPrimaryAttackPressed?.Invoke();
        }

        // / 키 누르고 있는 동안
        if (Keyboard.current.slashKey.isPressed && isPrimaryAttacking)
        {
            OnPrimaryAttackHeld?.Invoke();
        }

        // / 키 놓는 순간
        if (Keyboard.current.slashKey.wasReleasedThisFrame && isPrimaryAttacking)
        {
            isPrimaryAttacking = false;
            OnPrimaryAttackReleased?.Invoke();
        }
    }

    private void HandleSecondaryAttackInput()
    {
        if (Mouse.current == null) return;

        // 마우스 왼쪽 버튼 누르는 순간
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isSecondaryAttacking = true;
            OnSecondaryAttackPressed?.Invoke();
        }

        // 마우스 왼쪽 버튼 누르고 있는 동안
        if (Mouse.current.leftButton.isPressed && isSecondaryAttacking)
        {
            OnSecondaryAttackHeld?.Invoke();
        }

        // 마우스 왼쪽 버튼 놓는 순간
        if (Mouse.current.leftButton.wasReleasedThisFrame && isSecondaryAttacking)
        {
            isSecondaryAttacking = false;
            OnSecondaryAttackReleased?.Invoke();
        }
    }

    private void HandleInteractionInput()
    {
        if (Keyboard.current == null) return;

        // E 키 상호작용
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OnInteractPressed?.Invoke();
        }
    }

    // 공개 메서드
    public Vector2 GetCurrentMoveInput() => currentMoveInput;
    public bool IsMoving() => currentMoveInput.magnitude > 0.1f;
    public bool IsPrimaryAttacking() => isPrimaryAttacking;
    public bool IsSecondaryAttacking() => isSecondaryAttacking;
}