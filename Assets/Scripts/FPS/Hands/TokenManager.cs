using UnityEngine;

public class TokenManager : MonoBehaviour
{
    [SerializeField] private GameObject token;
    [SerializeField] private GameObject tokenPrefab;
    [SerializeField] private GameObject ammo;
    [SerializeField] private Transform camera;
    [SerializeField] private float travelSpeed;
    
    private MeshRenderer mesh;
    private AmmoManager ammoManager;
    private bool canShoot = true;

    void Awake()
    {
        mesh = token.GetComponent<MeshRenderer>();
        ammoManager = ammo.GetComponent<AmmoManager>();
    }

    public void EnableToken()
    {
        if (ammoManager.Count >= 1)
        {
            mesh.enabled = true;
            ammoManager.RemoveAmmo();
        }
    }

    public void DisableToken()
    {
        if (canShoot)
        {
            ShootToken();
        }

        if (ammoManager.Count == 0)
        {
            canShoot = false;
        }
        
        mesh.enabled = false;
    }

    private void ShootToken()
    {
        Transform launchPos = token.transform;
        Vector3 targetPos = camera.position + camera.forward * 100;
        Vector3 direction = (targetPos - launchPos.position).normalized;

        GameObject projectile = Instantiate(tokenPrefab, launchPos.position, launchPos.rotation);
        //projectile.layer = gameObject.layer;
        //print("My layer"+ LayerMask.LayerToName(projectile.layer));
        
        projectile.AddComponent<ProjectileManager>();

        Rigidbody rb = projectile.AddComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        SphereCollider sc = projectile.GetComponent<SphereCollider>();
        sc.enabled = true;

        rb.linearVelocity = (direction * travelSpeed);
    }
}