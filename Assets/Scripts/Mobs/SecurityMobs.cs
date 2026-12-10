using UnityEngine;

public class SecurityMobs : MonoBehaviour
{
    public Transform player;
    public Rigidbody rb;

    private void Start() {
        
        
    }

    private void Update() {
        Vector3 dir = (player.position - transform.position).normalized;
        rb.AddForce(dir * 10);
    }
}
