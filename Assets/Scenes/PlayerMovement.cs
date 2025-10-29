using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed of movement
    public float rotationSpeed = 150f;

    void Update()
    {
        // Get input axes (works with WASD and arrow keys by default)
        float moveX = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float moveZ = Input.GetAxis("Vertical");   // W/S or Up/Down

        // Build movement vector
        Vector3 move = new Vector3(moveX, 0, moveZ);

        transform.Rotate(Vector3.up, moveX * rotationSpeed * Time.deltaTime);
        transform.Translate(Vector3.forward * moveSpeed * moveZ * Time.deltaTime);
    }
}

