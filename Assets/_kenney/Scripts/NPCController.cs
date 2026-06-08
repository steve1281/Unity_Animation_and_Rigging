using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NPCController : MonoBehaviour
{
    public Animator animator;

    Dictionary<NPCAnimationState, String> behaviors = new()
    {
        {NPCAnimationState.Idle, "isIdling" },
        {NPCAnimationState.Jump, "isJumping" },
        {NPCAnimationState.Run, "isMoving" }
    };
    public enum NPCAnimationState
    {
        Idle, Jump, Run
    }

    [SerializeField] private NPCAnimationState initialState = NPCAnimationState.Idle;
    private NPCAnimationState currentState;

    void Start()
    {
        SetState(initialState);
    }
    private void Update()
    {
        transform.LookAt(GameManager.instance.GetCoinTransform());
    }
    public void SetState(NPCAnimationState state)
    {
        if (animator == null) return;
        animator.SetBool(behaviors[currentState], false);
        animator.SetBool(behaviors[state], true);
        currentState = state;
    }


}
