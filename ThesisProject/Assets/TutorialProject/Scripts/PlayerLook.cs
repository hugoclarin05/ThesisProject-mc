using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private int mouseSensitivity = 100;
    [SerializeField] private Transform playerCamera;

    [SerializeField] private Vector3 defaultLocalPosition = Vector3.zero; // 1st person
    [SerializeField] private Vector3 alternateLocalPosition = new Vector3(0.3f, -0.2f, 0.1f); // 3rd person

    private bool cameraToggled = false;

    private float xRotation = 0f;
    private float yRotation = 0f;

    private float mouseX = 0f;
    private float mouseY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        defaultLocalPosition = playerCamera.localPosition;
    }

    private void OnLook(InputValue input)
    {
        Vector2 v = input.Get<Vector2>();
        mouseX = v.x;
        mouseY = v.y;
    }

    private void OnPOV1(InputValue input)
    {
        if (input.Get<float>() > 0.5f)
        {
            cameraToggled = false; // first-person
        }
    }

    private void OnPOV2(InputValue input)
    {
        if (input.Get<float>() > 0.5f)
        {
            cameraToggled = true; // third-person
        }
    }

    void Update()
    {
        float scaledX = mouseX * Time.deltaTime * mouseSensitivity;
        float scaledY = mouseY * Time.deltaTime * mouseSensitivity;

        xRotation -= scaledY;
        xRotation = Mathf.Clamp(xRotation, -35f, 40f);

        yRotation += scaledX;

        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        Vector3 target = cameraToggled ? alternateLocalPosition : defaultLocalPosition;
        playerCamera.localPosition = target;
    }
}
