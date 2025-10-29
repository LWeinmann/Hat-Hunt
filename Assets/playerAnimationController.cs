using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Detect movement input
        bool forward = Input.GetKey(KeyCode.UpArrow);

        bool backwards = Input.GetKey(KeyCode.DownArrow);

        bool left = Input.GetKey(KeyCode.LeftArrow);

        bool right = Input.GetKey(KeyCode.RightArrow);

        // Set the parameter in the Animator
        anim.SetBool("isWalking", forward);
        anim.SetBool("isWalkingBackwards", backwards);
        anim.SetBool("isLeftTurn", left);
        anim.SetBool("isRightTurn", right);
    }
}

