using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInput : MonoBehaviour
{
    // 2. These variables are to hold the Action references
    InputAction moveAction;
    InputAction jumpAction;
    CharacterController characterController;
    [SerializeField]
    float moveSpeed = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = gameObject.GetComponent<CharacterController>();
        // 3. Find the references to the "Move" and "Jump" actions
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        // 4. Read the "Move" action value, which is a 2D vector
        // and the "Jump" action state, which is a boolean value

        
        Vector2 move = moveAction.ReadValue<Vector2>();
        // your movement code here

        if (move != Vector2.zero) { 
            characterController.Move(new Vector3(move.y,0,-move.x) * Time.deltaTime * moveSpeed);
        }

        if (jumpAction.IsPressed())
        {
            // your jump code here
        }
    }
}
