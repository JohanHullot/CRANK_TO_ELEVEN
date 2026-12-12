using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    private int bounces = 0;
    private int maxBounces = 1;

    void Start()
    {
        transform.localScale *= 3f;
    }

    void Update()
    {
        if (bounces > maxBounces)
        {
            Destroy(gameObject);
        }

        transform.localScale += Vector3.one * 5f * Time.deltaTime;
    }

    void OnCollisionEnter(Collision collision)
    {
        
        bounces += 1;
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player") || collision.gameObject.layer == LayerMask.NameToLayer("MechantMonsieur"))
        {
            Destroy(gameObject);
        }
    }
}