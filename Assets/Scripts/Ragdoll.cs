using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    public bool RagdollTrue = false;
    public Animator animator; // Your AI's Animator
    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;

    void Start()
    {
        // Get all rigidbodies and colliders in children
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();

        DisableRagdoll();
        EnableRagdoll();
    }
    public void EnableRagdoll()
    {
        animator.enabled = false;

        foreach (var rb in ragdollBodies)
        {
            rb.isKinematic = false;
        }

        foreach (var col in ragdollColliders)
        {
            col.enabled = true;
        }
    }
    public void DisableRagdoll()
    {
        foreach (var rb in ragdollBodies)
        {
            rb.isKinematic = true;
        }

        foreach (var col in ragdollColliders)
        {
            if (col.gameObject != this.gameObject)
                col.enabled = false;
        }
    }
        
}
