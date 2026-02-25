using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouvement : MonoBehaviour
{


    private Animator animator;

    [SerializeField] InputActionAsset actions;
    
    InputAction moveAction;
    InputAction attackAction;
    InputAction interactAction;
    InputAction jumpAction;
    [SerializeField] float rayLength = 1.1f;
    [SerializeField] PlayerStats playerStats;

    Rigidbody rb;

    private bool isGrounded;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        moveAction = actions.FindAction("Move");
        attackAction = actions.FindAction("Attack");
        jumpAction = actions.FindAction("Jump");
        interactAction = actions.FindAction("Interact");
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        attackAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        attackAction.Disable();
        jumpAction.Disable();
    }

    void Update()
    {
        Walking();
        Jumping();
        UpdateAnimations();
        CheckGround();
    }

    

    void Walking()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        // 1. Calcul de la direction (ton code précédent)
        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 desiredDirection = forward * input.y + right * input.x;

        // 2. Appliquer le mouvement
        Vector3 movement = desiredDirection * playerStats.speed * Time.deltaTime;
        rb.MovePosition(rb.position + movement);

        // 3. Rotation du personnage
        // On ne tourne que si le joueur donne un input (pour ne pas reset la rotation à 0)
        if (desiredDirection != Vector3.zero)
        {
            // On calcule la rotation cible vers laquelle on veut aller
            Quaternion targetRotation = Quaternion.LookRotation(desiredDirection);

            // On lisse la rotation actuelle vers la rotation cible
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, playerStats.rotationSpeed * Time.deltaTime));
        }
    }

    void Jumping()
    {
        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            rb.AddForce(Vector3.up * playerStats.jumpForce, ForceMode.Impulse);

            
            isGrounded = false;
        }
    }

    void UpdateAnimations()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        float currentSpeed = input.magnitude;

        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool("IsGrounded", isGrounded);
        if (isGrounded == false)
        {
            animator.SetTrigger("Jump");
        }
        else
        {
            animator.ResetTrigger("Jump");
        
        }
    }

    void CheckGround()
    {
        Collider col = GetComponent<Collider>();

        Vector3 origin = col.bounds.center;
        origin.y = col.bounds.min.y + 0.01f; // légèrement au-dessus du bas


        Debug.DrawRay(origin, Vector3.down * rayLength, Color.green);

        isGrounded = Physics.Raycast(origin, Vector3.down, rayLength);

        Debug.Log("Is Grounded: " + isGrounded);
    }
}