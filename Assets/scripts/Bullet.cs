using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Bullet : NetworkBehaviour
{
    Rigidbody rb;
    [SerializeField] float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        bulletDeath();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsServer) return;
        rb.linearVelocity = gameObject.transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(other.gameObject);
            Debug.Log("kill player");
            Destroy(gameObject);
        }
    }

    private IEnumerator bulletDeath()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
