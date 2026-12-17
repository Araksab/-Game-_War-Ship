using UnityEngine;
using UnityEngine.InputSystem;

public class MovementCoontroller : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float movementSpeed = 0.3f;
 
    Vector2 movement;
    Rigidbody2D rb2D;
    Animator animator;
    string animatorParameter = "AnimationState";

    enum CharacterState
    {
        walk_t0_Right = 1,
        walk_t0_Left = 2,
        walk_t0_Up = 3,
        walk_t0_Down = 4,
        idle_South = 5

    }

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(movement.x > 0)
        {
            animator.SetInteger(animatorParameter, (int)CharacterState.walk_t0_Right);
        }
        else if(movement.x < 0)
        {
            animator.SetInteger(animatorParameter, (int)CharacterState.walk_t0_Left);
        }
        else if(movement.y > 0)
        {
            animator.SetInteger(animatorParameter, (int)CharacterState.walk_t0_Up);
        }
        else if(movement.y < 0)
        {
            animator.SetInteger(animatorParameter, (int)CharacterState.walk_t0_Down);
        }
        else
        {
            animator.SetInteger(animatorParameter, (int)CharacterState.idle_South);
        }
    }

    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        movement.Normalize();
        rb2D.linearVelocity = movement * movementSpeed;
    }

}
