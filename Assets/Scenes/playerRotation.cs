using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    public float rotationSpeed = 5f; // Speed of movement

    void Update()
    {
        // Get input axes (works with WASD and arrow keys by default)
        float moveX = Input.GetAxis("Mouse X"); // A/D or Left/Right
        float moveZ = Input.GetAxis("Mouse Y");   // W/S or Up/Down

        // Build movement vector
        Vector3 spin = new Vector3(moveX, 0, moveZ);


        // Apply rotation
        transform.Rotate(spin * rotationSpeed);
    }
}