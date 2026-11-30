using UnityEngine;

public class WarriorIdleState : StateMachineBehaviour
{
    private AttackController attackController;
    private UnitMovement unitMovement;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        attackController = animator.GetComponent<AttackController>();
        attackController?.SetIdleMaterial();

        unitMovement = animator.GetComponent<UnitMovement>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (attackController == null)
        {
            attackController = animator.GetComponent<AttackController>();
        }

        if (attackController != null && attackController.targetToAttack != null)
        {
            animator.SetBool("isFollowing", true);
        }

        if (unitMovement.isCommandedToMove)
        {
            animator.SetBool("isMove", true);
        }
    }
}
