using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class CharacterAttackComponent : MonoBehaviour
{
    [SerializeField] private EnemyDetection enemyDetection;
    [SerializeField] private Animator animatorComponent;
    public PlayerControls playerControls;
    public bool isComboInitiated = false;
    private bool isComboWindowOpen = false;

    public bool isAttackCompleted = false;

    public bool ComboExit = false;


    [SerializeField] private CharacterController controller;   
    [SerializeField] private float stopDistance = 0.95f;
    [SerializeField] private float maxLungeDistance = 15f;
    private Tween lungeTween;

    public void ComboWindowOpen()
    {
        isComboWindowOpen = true;
     
    }
    public void ComboWindowClose()
    {
        isComboWindowOpen = false;
    }

    public void AttackCompleted(AnimationEvent e)
    {
        if(!IsFromActiveAttack(e)) return;   
        isAttackCompleted = true;
    }
    private bool IsFromActiveAttack(AnimationEvent e)
    {
        bool blending = animatorComponent.IsInTransition(0);
        AnimatorStateInfo target = blending
            ? animatorComponent.GetNextAnimatorStateInfo(0)
            : animatorComponent.GetCurrentAnimatorStateInfo(0);

        bool sameState = e.animatorStateInfo.fullPathHash == target.fullPathHash;
        bool leavingToNonAttack = !target.IsTag("Attack");

        return sameState || leavingToNonAttack;
    }
    public void CanExitForCombo()
    {
        ComboExit = true;
    }
    public void Impact()
    {

    }
    public void ResetAttackFlags()
    {
        isAttackCompleted = false;
        isComboInitiated = false;
        ComboExit = false;
        isComboWindowOpen = false;
    }

 
    private void Update()
    {
        if(isComboWindowOpen && playerControls.Player.Attack.WasPressedThisFrame() && !isComboInitiated)
        {
            isComboInitiated = true;
            Debug.Log("Combo initiated!");
        }
    }

    public void MoveTowardsEnemy()
    {
       float lungeDuration = CalculateLungeDuration();
        Transform target = enemyDetection.TargetEnemy;
        if (target == null) return;

        Vector3 enemyPos = target.transform.position;
        enemyPos.y = transform.position.y; 

        if (Vector3.Distance(transform.position, enemyPos) > maxLungeDistance) return;


        Vector3 destination = Vector3.MoveTowards(enemyPos, transform.position, stopDistance);
        lungeTween?.Kill();
        transform.DOLookAt(enemyPos, 0.2f, AxisConstraint.Y);

        lungeTween = DOTween.To(() => transform.position, x => controller.Move(x - transform.position), destination, lungeDuration)
            .SetEase(Ease.InOutSine);

    }

    private float CalculateLungeDuration()
    {
        float lungeDuration = 0.45f; // Default duration

        bool blending = animatorComponent.IsInTransition(0);
        AnimatorStateInfo state = blending ? animatorComponent.GetNextAnimatorStateInfo(0) : animatorComponent.GetCurrentAnimatorStateInfo(0);
        AnimatorClipInfo[] clipInfo = blending ? animatorComponent.GetNextAnimatorClipInfo(0) : animatorComponent.GetCurrentAnimatorClipInfo(0);

        if(clipInfo.Length == 0)
        {
            Debug.Log("No animation clips found in the current state.");
            return lungeDuration; // Default duration if no clips are found
        }

        AnimationClip clip = clipInfo[0].clip;

        foreach (AnimationEvent e in clip.events)
        {
            if (e.functionName != "Impact") continue;

            float clipTimeNow = state.normalizedTime * clip.length;
            float timeToImpact = e.time - clipTimeNow;
            float speed = state.speed * state.speedMultiplier;
            lungeDuration = Mathf.Max(timeToImpact / speed, 0.1f); 

        }
        return lungeDuration;
    }


}
