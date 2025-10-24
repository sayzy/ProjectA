using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 플레이어 이동, 회전을 담당하는 컴포넌트
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("이동 속도")]
    public float moveSpeed = 5f;

    [Header("Rotation Settings")]
    [Tooltip("회전 속도")]
    public float rotationSpeed = 10f;

    [Tooltip("회전 방식")]
    public RotationType rotationType = RotationType.Smooth;

    [Header("Animation")]
    public Animator animator;

    // Private variables
    private Rigidbody rb;
    private Vector2 moveInput;
    
    // PlayerCombat 참조
    private PlayerCombat playerCombat;

    public enum RotationType
    {
        Instant,
        Smooth
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCombat = GetComponent<PlayerCombat>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found! Please add a Rigidbody to this GameObject.");
        }
    }

    void Update()
    {
        HandleRotation();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    /// <summary>
    /// 외부에서 이동 입력을 설정 (InputHandler에서 호출)
    /// </summary>
    public void SetMoveInput(Vector2 input)
    {
        moveInput = input;
    }

    private void HandleMovement()
    {
        if (rb == null) return;

        // 공격 중이면 이동 불가
        if (playerCombat != null && playerCombat.IsAttacking)
        {
            // 공격 중에는 이동 속도를 0으로 설정
            Vector3 velocity = new Vector3(0, rb.linearVelocity.y, 0);
            rb.linearVelocity = velocity;
            
            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", 0);
            }
            return;
        }

        Vector3 normalVelocity = new Vector3(
            moveInput.x * moveSpeed,
            rb.linearVelocity.y,
            moveInput.y * moveSpeed
        );

        float currentMoveSpeed = normalVelocity.magnitude < 0.1f ? 0f : normalVelocity.magnitude;

        if (animator != null)
        {
            animator.SetFloat("MoveSpeed", currentMoveSpeed);
        }

        rb.linearVelocity = normalVelocity;
    }

    private void HandleRotation()
    {
        // 공격 중이면 회전도 불가
        if (playerCombat != null && playerCombat.IsAttacking)
        {
            return;
        }

        if (moveInput.magnitude > 0.1f)
        {
            Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            switch (rotationType)
            {
                case RotationType.Instant:
                    transform.rotation = targetRotation;
                    break;

                case RotationType.Smooth:
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed * Time.deltaTime
                    );
                    break;
            }
        }
    }

    // 공개 메서드들
    public Vector2 GetMoveInput() => moveInput;
    public bool IsMoving() => moveInput.magnitude > 0.1f;

    public void SetRotationType(RotationType newType) => rotationType = newType;
    public void SetRotationSpeed(float newSpeed) => rotationSpeed = newSpeed;

    void OnDrawGizmosSelected()
    {
        // 이동 방향 표시
        if (Application.isPlaying && moveInput.magnitude > 0.1f)
        {
            Gizmos.color = Color.blue;
            Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
            Gizmos.DrawLine(transform.position, transform.position + moveDirection * 2f);
        }

        // 캐릭터가 바라보는 방향 표시
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 1.5f);
        }
    }
}