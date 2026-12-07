using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerInput : NetworkBehaviour
{
    // 2. These variables are to hold the Action references
    InputAction moveAction = null;
    InputAction fireAction = null;
    CharacterController characterController = null;
    [SerializeField]
    float moveSpeed = 1.0f;
    bool onCooldown = false;
    [SerializeField]
    GameObject bulletSpawn;
    [SerializeField]
    GameObject bullet;
    

    // Start is called once before the first execution of Update after the NetworkBehaviour is created
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        characterController = gameObject.GetComponent<CharacterController>();
        if (IsOwner)
        {
            moveAction = InputSystem.actions.FindAction("Move");
            fireAction = InputSystem.actions.FindAction("Fire");
        }
    }
   

    // Update is called once per frame
    void Update()
    {     
        if (!IsOwner) return; 
        updateInputServerRpc(moveAction.ReadValue<Vector2>(), fireAction.IsPressed());
    }

    [Rpc(target: SendTo.Server)]
    private void updateInputServerRpc(Vector2 move, bool fire)
    {
        if (move != Vector2.zero)
        {
            Vector3 displacement = transform.TransformDirection(new Vector3(0f, 0f, -move.x)) * moveSpeed * Time.deltaTime;
            characterController.Move(displacement);
        }
        if (fire)
        {
            if (onCooldown) return;
            GameObject newBullet = Instantiate(bullet, bulletSpawn.transform.position, bulletSpawn.transform.rotation);
            newBullet.GetComponent<NetworkObject>().Spawn();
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
