using System;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    public Animator animator;
    public String initialState = "IsIdle";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetState(initialState);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SetState(String state)
    {
        if (animator == null)  return; 

        switch (state)
        {
            case "isMoving":
                animator.SetBool("isMoving", true);
                break;
            case "isJumping":
                animator.SetBool("isJumping", true);
                break;
            default:
                animator.SetBool("isMoving", false);
                animator.SetBool("isJumping", false);
                break;
        }
    }
}
