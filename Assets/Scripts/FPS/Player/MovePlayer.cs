using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovePlayer : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float movementSpeed;
    [SerializeField] private float groundDamp;
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private float jumpForce;
    [SerializeField] private float airControlMultiplier;
    [Header("Objects")]
    [SerializeField] private LayerMask ground;
    [SerializeField] private Transform playerOrientation;
    [Header("Inputs")]
    [SerializeField] private InputActionReference moveInput;
    [SerializeField] private InputActionReference jumpInput;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private float inputLR;
    private float inputFB;
    private bool grounded;

    void OnEnable()
    {
        jumpInput.action.performed += Jump;
    }

    void OnDisable()
    {
        jumpInput.action.performed -= Jump;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        GroundCheck();
        ReadInputs();
        LimitSpeed();
        HandleDamping();
    }

    void FixedUpdate()
    {
        Move();
    }

    private void ReadInputs()
    {
        Vector2 input = moveInput.action.ReadValue<Vector2>();
        
        inputLR = input.x;
        inputFB = input.y;
    }

    private void Move()
    {
        moveDirection = playerOrientation.forward * inputFB + playerOrientation.right * inputLR;

        if (grounded)
        {
            rb.AddForce(moveDirection.normalized * movementSpeed * 10f, ForceMode.Force);
        }
        else
        {
            rb.AddForce(moveDirection.normalized * movementSpeed * 10f * airControlMultiplier, ForceMode.Force);
        }
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (grounded)
        {
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void GroundCheck()
    {
        grounded = Physics.Raycast(rb.position, -transform.up, groundCheckDistance, ground);
    }

    private void HandleDamping()
    {
        if (grounded)
        {
            rb.linearDamping = groundDamp;
        }
        else
        {
            rb.linearDamping = 0;
        }
    }

    private void LimitSpeed()
    {
        Vector3 velocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (velocity.magnitude > movementSpeed)
        {
            Vector3 targetVelocity = velocity.normalized * movementSpeed;
            rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
        }
    }
}