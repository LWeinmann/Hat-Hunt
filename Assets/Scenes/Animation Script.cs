using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanController : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");


        if (moveX > 0 || moveZ > 0)
        {
            animator.SetBool("IsWalkingBackwards", false);
            animator.SetBool("IsWalkingForwards", true);
        }
        else if (moveX < 0 || moveZ < 0)
        {
            animator.SetBool("IsWalkingForwards", false);
            animator.SetBool("IsWalkingBackwards", true);
        }
        else
        {
            animator.SetBool("IsWalkingForwards", false);
            animator.SetBool("IsWalkingBackwards", false);
        }
    }
}
