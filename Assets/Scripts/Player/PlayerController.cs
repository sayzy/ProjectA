using System.Runtime.CompilerServices;
using UnityEngine;

/// <summary>
/// InputHandler, Movement, Combat를 연결하는 통합 컨트롤러
/// Inspector에서 각 컴포넌트를 연결해주면 자동으로 이벤트 바인딩
/// </summary>
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerCombat))]
public class PlayerController : MonoBehaviour
{
    private PlayerInputHandler inputHandler;
    private PlayerMovement movement;
    private PlayerCombat combat;

    private BowAnimatorController animatorController;

    void Awake()
    {
        // 컴포넌트 참조 가져오기
        inputHandler = GetComponent<PlayerInputHandler>();
        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
        animatorController = GetComponentInChildren<BowAnimatorController>();

        // 이벤트 연결
        SetupInputBindings();
    }

    private void SetupInputBindings()
    {
        if (inputHandler == null || movement == null || combat == null)
        {
            Debug.LogError("Required components not found!");
            return;
        }

        // 입력 이벤트를 각 담당 컴포넌트에 연결
        inputHandler.OnMoveInput.AddListener(movement.SetMoveInput);
        //inputHandler.OnAttackInput.AddListener(combat.Aim);

        inputHandler.OnPrimaryAttackPressed.AddListener(Combat.OnAttackPressed);
        inputHandler.OnPrimaryAttackReleased.AddListener(Combat.OnAttackReleased);

        //animatorController.OnAimEvent.AddListener(combat.Aim);
        //animatorController.OnFireEvent.AddListener(combat.Attack);
        animatorController.OnAnimationEventAttackPrevCompleted.AddListener(combat.OnAnimationEventAttackPrevCompleted);
    }

    void OnDestroy()
    {
        // 이벤트 연결 해제
        if (inputHandler != null && movement != null && combat != null)
        {
            inputHandler.OnMoveInput.RemoveListener(movement.SetMoveInput);
            //inputHandler.OnAttackInput.RemoveListener(combat.Aim);
            inputHandler.OnPrimaryAttackPressed.RemoveListener(Combat.OnAttackPressed);
            inputHandler.OnPrimaryAttackReleased.RemoveListener(Combat.OnAttackReleased);

            //animatorController.OnAimEvent.RemoveListener(combat.Aim);
            //animatorController.OnFireEvent.RemoveListener(combat.Attack);
            animatorController.OnAnimationEventAttackPrevCompleted.RemoveListener(combat.OnAnimationEventAttackPrevCompleted);
        }
    }

    // 필요시 외부에서 접근할 수 있는 공개 메서드들
    public PlayerInputHandler InputHandler => inputHandler;
    public PlayerMovement Movement => movement;
    public PlayerCombat Combat => combat;
}