using UnityEngine;
using UnityEngine.Events;
using Weapon;

/// <summary>
/// 플레이어 전투(공격) 담당 컴포넌트
/// </summary>
public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [Tooltip("공격 쿨다운 시간")]
    public float attackCooldown = 0.5f;

    [Header("References")]
    public Animator animator;
    
    [SerializeField]
    private RangedWeapon weapon;

    [Header("Events")]
    [Tooltip("공격 시 호출되는 이벤트")]
    public UnityEvent OnAttack;

    private float lastAttackTime;

    // Attack 버튼이 현재 눌려있는지
    private bool isPressed = false;
    
    // AttackPrev가 끝나고 홀드 상태인지
    private bool isHolding = false;
    
    // 발사 가능한 상태인지
    private bool m_canFire = false;

    public void Aim()
    {
        if (weapon != null)
        {
            Debug.Log("Aim!");
            weapon.TryAim();
        }
    }

    /// <summary>
    /// 공격 실행 (InputHandler에서 호출)
    /// </summary>
    public void Attack()
    {
        // 공격 쿨다운 체크
        if (Time.time - lastAttackTime < attackCooldown) return;

        lastAttackTime = Time.time;

        // 공격 이벤트 호출
        OnAttack?.Invoke();

        if (weapon != null)
        {
            Debug.Log("Attack!");
            weapon.TryFire();
        }
    }

    public void OnAttackPressed()
    {
        // ✅ 1단계: 실제 발사 가능한지 체크
        if (!CanAttack)
        {
            Debug.Log("Attack on cooldown - cannot fire");
            return;
        }

        // ✅ 2단계: 이미 공격 진행 중이면 강제 종료하고 새로 시작
        if (IsAttacking)
        {
            Debug.Log("Already attacking - ignoring new attack input");
            return;
        }

        // 이전 트리거 초기화
        animator.ResetTrigger("Attack");

        isPressed = true;
        isHolding = false;
        m_canFire = true;

        // 트리거 설정
        animator.SetTrigger("Attack");
        animator.SetBool("HoldingBow", true);

        // 현재 Animator 상태 출력
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        Debug.Log($"Start drawing bow - Current state: {stateInfo.IsName("AttackPrev")} / normalizedTime: {stateInfo.normalizedTime}");
    }

    public void OnAttackReleased()
    {
        if (!IsAttacking)
        {
            Debug.Log("Key released but not in attack state - ignoring");
            return;
        }

        isPressed = false;
        Debug.Log($"Key released (isHolding:{isHolding}, IsAttacking:{IsAttacking})");

        // 홀드 상태였으면 즉시 발사
        if (isHolding)
        {
            Fire();
        }
        else
        {
            Debug.Log("AttackPrev still playing - will fire when complete");
        }   
    }

    public void Fire()
    {
        Debug.Log("Arrow Fired!");

        // 상태 초기화
        m_canFire = false;
        isHolding = false;
        isPressed = false;

        // Animator 상태를 명확히 전환
        animator.SetBool("HoldingBow", false);
        animator.ResetTrigger("Attack"); // Attack 트리거 초기화

        // 실제 발사 실행
        Attack();
    }

    public void OnAnimationEventAttackPrevCompleted()
    {
        Debug.Log($"AttackPrev Completed (isPressed:{isPressed}, IsAttacking:{IsAttacking})");

        // 발사 가능 상태가 아니면 무시
        if (!IsAttacking)
        {
            Debug.LogWarning("AttackPrev Completed but canFire is false - ignoring");

            // 강제로 상태 초기화 (무한 반복 방지)
            animator.SetBool("HoldingBow", false);
            animator.ResetTrigger("Attack");
            return;
        }

        // 조준 실행
        Aim();

        // 이미 홀드 상태이면 무시 (중복 호출 방지)
        if (isHolding)
        {
            Debug.LogWarning("Already in holding state - ignoring duplicate event");
            return;
        }

        // 버튼이 아직 눌려있으면 홀드 상태로 전환
        if (isPressed)
        {
            isHolding = true;
            animator.SetBool("HoldingBow", true);
            Debug.Log("Entering hold state");
        }
        // 버튼이 이미 놓여졌으면 즉시 발사
        else
        {
            Fire();
        }
    }

    // 공개 메서드들
    public bool CanAttack => Time.time - lastAttackTime >= attackCooldown;
    public bool IsAttacking => m_canFire;
    public float GetAttackCooldownRemaining() => Mathf.Max(0, attackCooldown - (Time.time - lastAttackTime));
}