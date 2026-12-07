using UnityEngine;
using UnityEngine.InputSystem;

public class ShootAnimationController : MonoBehaviour
{
    [SerializeField] private InputActionReference shootInput;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.speed = 1f;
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
}