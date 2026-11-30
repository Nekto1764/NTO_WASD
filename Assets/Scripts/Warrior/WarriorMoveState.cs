using UnityEngine;

public class WarriorMoveState : StateMachineBehaviour
{
    private UnitMovement unitMovement;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        unitMovement = animator.GetComponent<UnitMovement>();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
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
