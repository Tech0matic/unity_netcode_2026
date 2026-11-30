using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInput : MonoBehaviour
{
    // 2. These variables are to hold the Action references
    InputAction moveAction;
    InputAction fireAction;
    CharacterController characterController;
    [SerializeField]
    float moveSpeed = 1.0f;
    bool onCooldown = false;
    [SerializeField]
    GameObject bulletSpawn;
    [SerializeField]
    GameObject bullet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = gameObject.GetComponent<CharacterController>();
        // 3. Find the references to the "Move" and "Jump" actions
        moveAction = InputSystem.actions.FindAction("Move");
        fireAction = InputSystem.actions.FindAction("Fire");
    }

    // Update is called once per frame
    void Update()
    {
        // 4. Read the "Move" action value, which is a 2D vector        
        Vector2 move = moveAction.ReadValue<Vector2>();
        if (move != Vector2.zero) {
            Vector3 displacement = transform.TransformDirection(new Vector3(0f, 0f, -move.x))* moveSpeed * Time.deltaTime;
            characterController.Move(displacement);
        }
        if (fireAction.IsPressed())
        {
            if (onCooldown) return;
            Instantiate(bullet,bulletSpawn.transform.position,bulletSpawn.transform.rotation);
            StartCoroutine(FireCooldown());
        }
    }

    private IEnumerator FireCooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(1f);
        onCooldown = false;
    }

}
