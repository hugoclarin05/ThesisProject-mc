using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody characterRB;
    private Vector3 movementInput;
    private Vector3 movementVector;

    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float sprintMultiplier = 1.5f;

    private bool crouch = false;
    private bool sprint = false;

    void Start()
    {
        characterRB = GetComponent<Rigidbody>();
    }

    private void OnMovement(InputValue input)
    {
        Vector2 v = input.Get<Vector2>();
        movementInput = new Vector3(v.x, 0f, v.y);
    }

    private void OnMovementStop(InputValue input)
    {
        movementInput = Vector3.zero;
        movementVector = Vector3.zero;


        characterRB.velocity = new Vector3(0f, characterRB.velocity.y, 0f);
    }

    private void OnCrouch(InputValue input)
    {
        crouch = input.Get<float>() > 0.5f;
    }

    private void OnCrouchStop(InputValue input)
    {
        crouch = false;
    }

    private void OnSprint(InputValue input)
    {
        sprint = input.Get<float>() > 0.5f;
    }

    private void OnSprintStop(InputValue input)
    {
        sprint = false;
    }

    private void OnJump(InputValue input)
    {
        float value = input.Get<float>();
        if (value > 0.5f && characterRB != null && IsGrounded())
        {
            characterRB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void Update()
    {
        float effectiveSpeed = movementSpeed;

        if (crouch)
        {
            effectiveSpeed = movementSpeed * 0.5f;
        }

        else if (sprint)
        {
            effectiveSpeed = movementSpeed * sprintMultiplier;
        }

        if (movementInput.sqrMagnitude > 0f && characterRB != null)
        {
            movementVector = transform.right * movementInput.x + transform.forward * movementInput.z;
            movementVector.y = 0f;

            Vector3 currentVelocity = characterRB.velocity;
            Vector3 horizontalVelocity = movementVector * Time.fixedDeltaTime * effectiveSpeed;
            characterRB.velocity = new Vector3(horizontalVelocity.x, currentVelocity.y, horizontalVelocity.z);
        }
    }

    private bool IsGrounded()
    {
        Collider col = GetComponent<Collider>();
        float checkDistance = (col != null) ? col.bounds.extents.y + 0.1f : 1.1f;
        return Physics.Raycast(transform.position, Vector3.down, checkDistance);
    }
}
