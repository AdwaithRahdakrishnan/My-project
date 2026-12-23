using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    InputAction moveAction;
    InputAction jumpAction;
    public Rigidbody rb;

    void Start()
    {
        //getting the reference to the player actions from the InputSystem
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");

    }

    void Update()
    {
        //read the player input 
        Vector2 move = moveAction.ReadValue<Vector2>();

        //apply the force to the ball through the rigidbody 
        rb.linearVelocity = new Vector2(move.x * speed, rb.linearVelocity.y); //hel
    }
}