using UnityEngine;
using UnityEngine.InputSystem;

public class ShootAnimationController : MonoBehaviour
{
    [SerializeField] private InputActionReference shootInput;
    [SerializeField] private float speedMultiplier;

    public float SpeedMultiplier{get {return speedMultiplier;} set {speedMultiplier = value;}}

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.speed = speedMultiplier;
    }

    void OnEnable()
    {
        shootInput.action.started += Shoot;
        shootInput.action.canceled += CancelShoot;
    }

    void OnDisable()
    {
        shootInput.action.started -= Shoot;
        shootInput.action.canceled -= CancelShoot;
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        animator.SetBool("Shooting", true);
    }

    private void CancelShoot(InputAction.CallbackContext context)
    {
        animator.SetBool("Shooting", false);
    }

    public void UpdateSpeed()
    {
        animator.speed = speedMultiplier;
    }
}