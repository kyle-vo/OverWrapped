using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ToyController : MonoBehaviour
{
    public GameObject toy; // The toy GameObject to control
    //private Transform playerHand; // Reference to the player's hand
    private Rigidbody toyRigidbody; // Rigidbody of the toy
    private bool previousIsHeldState = false;

    void Start()
    {
        toyRigidbody = toy.GetComponent<Rigidbody>(); // Cache the Rigidbody once in Start()
    }

    void FixedUpdate()
    {
        bool toyIsHeld = isHeld();
        if (previousIsHeldState == toyIsHeld) return;  // Small optimization to avoid resetting same values
        // Exclude layers based on whether the toy is held or not
        if (!toyIsHeld)
        {
            toyRigidbody.useGravity = true;
            toyRigidbody.excludeLayers = LayerMask.GetMask("Player");
            toyRigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous; // Use continuous detection when falling
            toyRigidbody.constraints = RigidbodyConstraints.None; // Allow full movement
        }
        else
        {
            toyRigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete; // Use discrete detection when held
            toyRigidbody.useGravity = false; // Disable gravity when held
            toyRigidbody.constraints = RigidbodyConstraints.FreezePosition; // Freeze all movement when held
            toyRigidbody.excludeLayers = LayerMask.GetMask("Default", "Player", "Table");
        }
        previousIsHeldState = toyIsHeld;
     }

    private void OnCollisionEnter(Collision collision)
    {
        if(isGrounded()) toyRigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
    }

    bool isHeld()
    {
        // Check if the toy is a child of the player's hand
        Transform toyParent = toy.transform.parent;
        if (toyParent == null) return false;

        return toyParent.CompareTag("PlayerHand");
    }

    bool isGrounded()
    {
        // Check if the toy is grounded based on its vertical velocity
        return Mathf.Abs(toyRigidbody.velocity.y) < 0.01f; // Using a threshold for floating-point precision issues
    }
}
