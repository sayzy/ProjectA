using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
public class BowAnimatorController : MonoBehaviour
{
    private Animator animator;

    public UnityEvent OnAnimationEventAttackPrevCompleted;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        // 초기 상태 강제 설정
        animator.SetBool("HoldingBow", false);
        animator.ResetTrigger("Attack");
        Debug.Log("BowAnimatorController initialized");
    }

    /// <summary>
    /// Animation Event로 호출됨
    /// AttackPrev 애니메이션이 끝날 때 자동으로 호출됩니다
    /// </summary>
    public void AnimationEventAttackPrevCompleted()
    {
        Debug.Log("AttackPrev Animation Completed - Notifying PlayerCombat");
        OnAnimationEventAttackPrevCompleted?.Invoke();
    }
}