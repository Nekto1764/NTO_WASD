using UnityEngine;

public class WarriorMoveState : StateMachineBehaviour
{
    private UnitMovement unitMovement;
    private AttackController attackController;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        unitMovement = animator.GetComponent<UnitMovement>();
        attackController = animator.GetComponent<AttackController>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (attackController.isPlayer)
        {
            if (!unitMovement.isCommandedToMove)
            {
                animator.SetBool("isMove", false);
            }
            else
            {
                animator.SetBool("isIdle", true);
            }
        }
    }
}
